using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Autodesk.Revit.DB;
using EngineeringBim.Application.Features.VisualExports;
using EngineeringBim.Application.Features.WallTakeoffs;
using EngineeringBim.Application.Ifc;
using EngineeringBim.Revit.VisualViews;
using View = Autodesk.Revit.DB.View;

namespace EngineeringBim.Revit.VisualExports;

public sealed class RevitVisualExportService
{
    private static readonly string[] ViewIds = ["V01", "V02"];

    public IReadOnlyList<VisualExportView> Preview(Document document, VisualExportConfiguration configuration)
    {
        configuration.Validate();
        return ResolveViews(document, configuration).Select(entry => Describe(entry.Id, entry.View)).ToArray();
    }

    public VisualExportResult Export(
        Document document,
        VisualExportConfiguration configuration,
        VisualExportRequest request,
        IReadOnlyList<VisualExportView> approvedViews)
    {
        ArgumentNullException.ThrowIfNull(approvedViews);
        configuration.Validate();
        request.Validate();
        var views = ResolveViews(document, configuration);
        var descriptions = views.Select(entry => Describe(entry.Id, entry.View)).ToArray();
        if (!descriptions.SequenceEqual(approvedViews))
            throw new InvalidOperationException("As vistas mudaram após a confirmação. Execute o comando novamente.");
        if (!Directory.Exists(request.OutputRoot))
            throw new DirectoryNotFoundException("A pasta de saída selecionada não existe.");

        var createdUtc = DateTimeOffset.UtcNow;
        var output = Path.Combine(Path.GetFullPath(request.OutputRoot),
            VisualExportNames.RunFolder(request, createdUtc, Guid.NewGuid()));
        if (Directory.Exists(output) || File.Exists(output))
            throw new IOException("A pasta de execução já existe.");
        Directory.CreateDirectory(output);

        try
        {
            var artifacts = new List<VisualExportArtifact>();
            var wallPhases = new List<WallPhaseAudit>();
            var elementPhases = new List<ElementPhaseAudit>();
            foreach (var (id, view) in views)
            {
                var stem = VisualExportNames.FileStem(request, id);
                if (configuration.IncludesPng)
                {
                    var path = ExportPng(document, view, configuration.ImageWidthPixels, output, stem, id);
                    using var stream = File.OpenRead(path);
                    var dimensions = ExportFileHeaders.ReadPngDimensions(stream);
                    artifacts.Add(DescribeFile(id, "PNG", path, dimensions.Width, dimensions.Height));
                }
                if (configuration.IncludesIfc)
                {
                    var path = ExportIfc(document, view, output, stem);
                    using var stream = File.OpenRead(path);
                    if (!ExportFileHeaders.HasIfc4Header(stream))
                        throw new InvalidDataException($"O arquivo {stem}.ifc não apresenta cabeçalho IFC4.");
                    artifacts.Add(DescribeFile(id, "IFC4RV", path, null, null));
                    artifacts.Add(DescribeFile(id, "IFC-QTO-AUDIT", Path.ChangeExtension(path, "roof-quantities.json"), null, null));
                    var file = IfcStepDocument.Parse(File.ReadAllText(path));
                    wallPhases.Add(CheckWallPhases(document, view, id, file));
                    elementPhases.AddRange(CheckElementPhases(document, view, id, file));
                }
            }

            var limitations = new List<string>
            {
                "A conferência visual e geométrica dos arquivos exportados permanece pendente.",
                "Fundos não uniformes exigem conferência visual do enquadramento.",
                "O IFC é solicitado com o filtro da vista. Confira os elementos exportados. A câmera não é garantida no intercâmbio.",
                "Materiais, categorias e propriedades podem variar conforme o exportador IFC.",
                "A correção de dupla conversão de área em partes extrudadas de cobertura é registrada nos arquivos roof-quantities.json. Outros cenários exigem conferência específica."
            };
            limitations.AddRange(wallPhases.Select(audit => $"Fases das paredes. {audit.Describe()}"));
            limitations.AddRange(elementPhases.Select(audit => $"Fases de coberturas e pisos. {audit.Describe()}"));
            if (configuration.IncludesIfc) limitations.Add(ElementPhaseExport.Scope);
            if (artifacts.Any(a => a.Format == "PNG" && a.WidthPixels != configuration.ImageWidthPixels))
                limitations.Add("A largura real de pelo menos uma imagem difere da largura solicitada.");
            if (configuration.IncludesPng)
                limitations.AddRange(descriptions.Select(view => view.DescribeVisibleLevels()).OfType<string>());
            if (configuration.IncludesPng)
                limitations.Add("O PNG preserva a proporção exportada pelo Revit e não possui escala métrica garantida.");

            var units = document.GetUnits().GetFormatOptions(SpecTypeId.Length).GetUnitTypeId().TypeId;
            var manifest = new VisualExportManifest(1, request.ProjectCode, request.Revision, createdUtc,
                document.Application.VersionNumber, document.Application.VersionBuild, units,
                "Origem interna do projeto, posições em metros", configuration.IncludesPng ? configuration.ImageWidthPixels : null, descriptions, artifacts, limitations, wallPhases, elementPhases);
            WriteNew(Path.Combine(output, "manifest.json"), JsonSerializer.Serialize(manifest,
                new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase, WriteIndented = true }));
            WriteNew(Path.Combine(output, "relatorio.md"), MakeReport(manifest));
            return new VisualExportResult(output, manifest);
        }
        catch (Exception error)
        {
            throw new InvalidOperationException(
                $"A exportação não foi concluída. Arquivos parciais podem permanecer em {output}. {error.Message}", error);
        }
    }

    private static IReadOnlyList<(string Id, View3D View)> ResolveViews(
        Document document, VisualExportConfiguration configuration)
    {
        if (document is null || !document.IsValidObject || document.IsFamilyDocument || document.IsLinked
            || document.IsReadOnly || document.IsModifiable)
            throw new InvalidOperationException("Use um projeto válido e editável, sem transação aberta.");
        if (configuration.IncludesIfc
            && new FilteredElementCollector(document).OfClass(typeof(RevitLinkInstance)).Any())
            throw new InvalidOperationException("O projeto contém vínculos RVT. A exportação IFC desses vínculos exige validação específica.");

        var schema = ManagedViewStorage.FindSchema()
            ?? throw new InvalidOperationException("As vistas gerenciadas V01 e V02 ainda não existem.");
        var candidates = new FilteredElementCollector(document).OfClass(typeof(View3D)).Cast<View3D>()
            .Where(view => view.IsValidObject && !view.IsTemplate)
            .Select(view => (Key: ManagedViewStorage.ReadKey(view, schema), View: view)).ToArray();
        var result = new List<(string Id, View3D View)>();
        foreach (var id in ViewIds)
        {
            var matches = candidates.Where(candidate => candidate.Key == id).ToArray();
            if (matches.Length != 1 || matches[0].View.IsPerspective || !matches[0].View.CanBePrinted)
                throw new InvalidOperationException($"É necessária uma única vista 3D ortográfica gerenciada e exportável para {id}.");
            result.Add((id, matches[0].View));
        }
        return result;
    }

    private static VisualExportView Describe(string id, View3D view)
    {
        using var orientation = view.GetOrientation();
        using var saved = view.GetSavedOrientation();
        if (orientation.EyePosition.DistanceTo(saved.EyePosition) > 1e-6
            || orientation.UpDirection.DistanceTo(saved.UpDirection) > 1e-6
            || orientation.ForwardDirection.DistanceTo(saved.ForwardDirection) > 1e-6)
            throw new InvalidOperationException($"A orientação de {id} difere da orientação salva. Revise a vista antes de exportar.");
        var roof = new ElementId(BuiltInCategory.OST_Roofs);
        bool? roofHidden = view.CanCategoryBeHidden(roof) ? view.GetCategoryHidden(roof) : null;
        var levels = new ElementId(BuiltInCategory.OST_Levels);
        bool? levelsHidden = view.CanCategoryBeHidden(levels) ? view.GetCategoryHidden(levels) : null;
        var phase = view.Document.GetElement(ViewPhaseId(view)) as Phase;
        var filter = view.get_Parameter(BuiltInParameter.VIEW_PHASE_FILTER)?.AsElementId() ?? ElementId.InvalidElementId;
        return new VisualExportView(id, view.Name, view.UniqueId, view.Scale, view.DisplayStyle.ToString(), roofHidden,
            Position(orientation.EyePosition), Direction(orientation.UpDirection), Direction(orientation.ForwardDirection),
            phase?.Name, view.Document.GetElement(filter)?.Name,
            OutOfPhase(BuiltInCategory.OST_Walls), OutOfPhase(BuiltInCategory.OST_Roofs), OutOfPhase(BuiltInCategory.OST_Floors),
            levelsHidden);

        PhaseOmissions OutOfPhase(BuiltInCategory category) =>
            PhaseOmissions.Count(Collect(view.Document, category).Select(element => SituationOf(element, phase)));
    }

    private static ElementId ViewPhaseId(View view) =>
        view.get_Parameter(BuiltInParameter.VIEW_PHASE)?.AsElementId() ?? ElementId.InvalidElementId;

    private static IEnumerable<Element> Collect(Document document, BuiltInCategory category) =>
        new FilteredElementCollector(document).OfCategory(category).WhereElementIsNotElementType();

    private static ModelWall Describe(Element wall, Phase? viewPhase)
    {
        string? NameOf(ElementId id) => wall.Document.GetElement(id)?.Name;
        var tag = TagOf(wall);
        return wall.CreatedPhaseId == ElementId.InvalidElementId ? new(tag, null, null, PhaseSituation.InPhase)
            : new(tag, NameOf(wall.CreatedPhaseId), NameOf(wall.DemolishedPhaseId), SituationOf(wall, viewPhase));
    }

    private static string TagOf(Element element) => element.Id.Value.ToString(CultureInfo.InvariantCulture);

    private static PhaseSituation SituationOf(Element element, Phase? viewPhase) =>
        viewPhase is null || element.CreatedPhaseId == ElementId.InvalidElementId ? PhaseSituation.InPhase : element.GetPhaseStatus(viewPhase.Id) switch
        {
            ElementOnPhaseStatus.Demolished or ElementOnPhaseStatus.Past => PhaseSituation.Demolished,
            ElementOnPhaseStatus.Temporary => PhaseSituation.Temporary,
            ElementOnPhaseStatus.Future => PhaseSituation.Future,
            _ => PhaseSituation.InPhase
        };

    private static WallPhaseAudit CheckWallPhases(Document document, View3D view, string id, IfcStepDocument step)
    {
        var phase = document.GetElement(ViewPhaseId(view)) as Phase;
        var file = IfcWallPhaseReader.Read(step);
        // Elements of other categories can also be exported as walls, so the file is checked against the element it points to.
        var exported = file.Select(wall => long.TryParse(wall.Tag, CultureInfo.InvariantCulture, out long value)
            ? document.GetElement(new ElementId(value)) : null).OfType<Element>();
        var model = Collect(document, BuiltInCategory.OST_Walls).Concat(exported).DistinctBy(wall => wall.Id.Value).Select(wall => Describe(wall, phase)).ToArray();
        return WallPhaseExport.Check(id, phase?.Name, file, model);
    }

    private static IEnumerable<ElementPhaseAudit> CheckElementPhases(Document document, View3D view, string id, IfcStepDocument step)
    {
        var phase = document.GetElement(ViewPhaseId(view)) as Phase;
        var tags = ElementPhaseExport.ReadTags(step);
        return new (string Name, BuiltInCategory Category)[] { (ElementPhaseExport.Roofs, BuiltInCategory.OST_Roofs), (ElementPhaseExport.Floors, BuiltInCategory.OST_Floors) }
            .Select(item => ElementPhaseExport.Check(id, item.Name, tags,
                Collect(document, item.Category).Select(element => new ModelElement(TagOf(element), SituationOf(element, phase))).ToArray()));
    }

    private static ExportVector Position(XYZ value) => new(
        UnitUtils.ConvertFromInternalUnits(value.X, UnitTypeId.Meters),
        UnitUtils.ConvertFromInternalUnits(value.Y, UnitTypeId.Meters),
        UnitUtils.ConvertFromInternalUnits(value.Z, UnitTypeId.Meters));

    private static ExportVector Direction(XYZ value) => new(value.X, value.Y, value.Z);

    private static string ExportPng(Document document, View3D view, int width, string directory, string stem, string id)
        => PngViewExporter.Export(document, view, width, directory, stem, id);

    private static string ExportIfc(Document document, View3D view, string directory, string stem)
    {
        var phaseDefinition = Path.Combine(directory, stem + ".phase-properties.txt");
        WriteNew(phaseDefinition, WallPhaseExport.Definition(LabelUtils.GetLabelFor(BuiltInParameter.PHASE_CREATED),
            LabelUtils.GetLabelFor(BuiltInParameter.PHASE_DEMOLISHED)));
        using var transaction = new Transaction(document, "Exportação IFC temporária");
        if (transaction.Start() != TransactionStatus.Started)
            throw new InvalidOperationException("Não foi possível iniciar a transação temporária do IFC.");

        IFCParameterTemplate? template = null;
        (bool CommonPropertySets, bool BaseQuantities)? original = null;
        try
        {
            var failures = new RollBackOnViewErrors();
            var handling = transaction.GetFailureHandlingOptions();
            handling.SetFailuresPreprocessor(failures);
            handling.SetClearAfterRollback(true);
            transaction.SetFailureHandlingOptions(handling);

            template = IFCParameterTemplate.GetOrCreateInSessionTemplate(document);
            original = (template.ExportIFCCommonPropertySets, template.ExportIFCBaseQuantities);
            template.ExportIFCCommonPropertySets = true;
            template.ExportIFCBaseQuantities = true;

            using var options = new IFCExportOptions
            {
                FileVersion = IFCVersion.IFC4RV,
                FilterViewId = view.Id
            };
            options.ExportBaseQuantities = true;
            options.AddOption("ExportIFCCommonPropertySets", "true");
            options.AddOption("VisibleElementsOfCurrentView", "true");
            options.AddOption("StoreIFCGUID", "false");
            options.AddOption("ExportLinkedFiles", "0");
            options.AddOption("ExportUserDefinedPsets", "true");
            options.AddOption("ExportUserDefinedPsetsFileName", phaseDefinition);
            if (!document.Export(directory, stem, options))
                throw new InvalidOperationException("O Revit informou falha na exportação IFC.");
        }
        finally
        {
            try
            {
                if (template is not null && original is { } saved)
                {
                    try
                    {
                        template.ExportIFCCommonPropertySets = saved.CommonPropertySets;
                    }
                    finally
                    {
                        template.ExportIFCBaseQuantities = saved.BaseQuantities;
                    }
                }
            }
            finally
            {
                try
                {
                    template?.Dispose();
                }
                finally
                {
                    var status = transaction.GetStatus();
                    if (status == TransactionStatus.Started) status = transaction.RollBack();
                    if (status != TransactionStatus.RolledBack)
                        throw new InvalidOperationException($"A reversão da transação IFC retornou {status}. Não salve o modelo.");
                }
            }
        }
        var path = Path.Combine(directory, stem + ".ifc");
        if (!File.Exists(path)) throw new FileNotFoundException("O Revit não produziu o IFC esperado.", path);
        var originalHash = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
        var correction = IfcRoofQuantityCorrection.Correct(File.ReadAllText(path));
        if (correction.Changes.Count != 0)
        {
            // Keep the Autodesk output as evidence; hash the corrected IFC only after this step.
            File.Copy(path, Path.ChangeExtension(path, "autodesk-original.ifc"), overwrite: false);
            File.WriteAllText(path, correction.Step, new UTF8Encoding(false));
        }
        WriteNew(Path.ChangeExtension(path, "roof-quantities.json"), JsonSerializer.Serialize(new
        {
            schemaVersion = 1,
            method = "Autodesk double area conversion; quantities reconciled with extruded roof geometry",
            originalSha256 = originalHash,
            correctedSha256 = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant(),
            originalFile = correction.Changes.Count == 0 ? null : Path.GetFileName(Path.ChangeExtension(path, "autodesk-original.ifc")),
            correctedQuantityCount = correction.Changes.Count,
            changes = correction.Changes
        }, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase, WriteIndented = true }));
        return path;
    }

    private static VisualExportArtifact DescribeFile(string id, string format, string path, int? width, int? height)
    {
        using var stream = File.OpenRead(path);
        var hash = Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant();
        return new VisualExportArtifact(id, format, Path.GetFileName(path), stream.Length, hash, width, height);
    }

    private static void WriteNew(string path, string content)
    {
        using var stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        using var writer = new StreamWriter(stream, new UTF8Encoding(false));
        writer.Write(content);
    }

    private static string VectorText(ExportVector vector) =>
        FormattableString.Invariant($"({vector.X:R}, {vector.Y:R}, {vector.Z:R})");

    private static string MakeReport(VisualExportManifest manifest)
    {
        var lines = new List<string>
        {
            "# Relatório VIS-004",
            "",
            $"Projeto {manifest.ProjectCode} · Revisão {manifest.Revision}",
            $"Revit {manifest.RevitVersion} · Build {manifest.RevitBuild}",
            $"Unidade de comprimento de exibição {manifest.DisplayLengthUnit}",
            $"Coordenadas {manifest.CoordinateBasis}",
            "",
            "## Vistas"
        };
        foreach (var view in manifest.Views)
        {
            lines.Add($"- {view.Id} — {view.Name}, escala da vista 1:{view.ScaleDenominator}, estilo {view.DisplayStyle}, cobertura oculta {view.RoofHidden?.ToString() ?? "indisponível"}.");
            lines.Add($"  Posição em metros {VectorText(view.EyeMeters)}, direção superior {VectorText(view.UpDirection)}, direção frontal {VectorText(view.ForwardDirection)}.");
            lines.Add($"  Fase {view.Phase ?? "não definida"}, filtro de fase {view.PhaseFilter ?? "não definido"}.");
        }
        if (manifest.RequestedImageWidthPixels is int requestedWidth)
            lines.Add($"Largura PNG solicitada {requestedWidth} pixels.");
        lines.AddRange(["", "## Arquivos"]);
        foreach (var artifact in manifest.Artifacts)
            lines.Add($"- {artifact.FileName} — {artifact.Bytes} bytes, SHA-256 {artifact.Sha256}."
                + (artifact.WidthPixels is int width ? $" Imagem {width} × {artifact.HeightPixels} pixels." : ""));
        lines.AddRange(["", "## Limitações"]);
        lines.AddRange(manifest.Limitations.Select(item => "- " + item));
        return string.Join(Environment.NewLine, lines) + Environment.NewLine;
    }
}
