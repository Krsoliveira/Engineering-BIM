using System.IO;
using Autodesk.Revit.DB;

namespace EngineeringBim.Revit.VisualExports;

internal static class PngViewExporter
{
    internal static string Export(Document document, View3D view, int width, string directory, string stem, string id)
    {
        var prefix = $"__{id}_{Guid.NewGuid():N}";
        using var options = new ImageExportOptions
        {
            FilePath = Path.Combine(directory, prefix),
            ExportRange = ExportRange.SetOfViews,
            ZoomType = ZoomFitType.FitToPage,
            FitDirection = FitDirectionType.Horizontal,
            PixelSize = width,
            HLRandWFViewsFileType = ImageFileType.PNG,
            ShadowViewsFileType = ImageFileType.PNG,
            ShouldCreateWebSite = false
        };
        options.SetViewsAndSheets([view.Id]);
        document.ExportImage(options);

        var files = Directory.GetFiles(directory, prefix + "*.png", SearchOption.TopDirectoryOnly);
        if (files.Length != 1)
            throw new IOException($"O Revit produziu {files.Length} imagens para {id}, era esperada uma.");
        var destination = Path.Combine(directory, stem + ".png");
        PngFramingInspector.Normalize(files[0], destination);
        File.Delete(files[0]);
        return destination;
    }
}
