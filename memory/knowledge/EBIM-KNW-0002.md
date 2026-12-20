# Conhecimento | Monólito modular e organização por funcionalidade

## Metadados para o índice

```json
{
  "id": "EBIM-KNW-0002",
  "type": "knowledge",
  "path": "knowledge/EBIM-KNW-0002.md",
  "status": "DRAFT",
  "title": "Monólito modular e organização por funcionalidade",
  "stage": "MEM-003.C.3.A",
  "category": "arquitetura",
  "context": "Engineering-BIM, Model Inspector, C# 14 e .NET 10",
  "createdOn": "2026-12-18",
  "updatedOn": "2026-12-18",
  "validity": "DRAFT",
  "tags": [
    "csharp",
    "arquitetura",
    "monolito-modular"
  ],
  "evidence": [
    "https://learn.microsoft.com/en-us/dotnet/architecture/modern-web-apps-azure/common-web-application-architectures",
    "../EngineeringBim.slnx",
    "../src/EngineeringBim.Application/Features/ModelInspection/GetModelInfoHandler.cs",
    "../src/EngineeringBim.Revit/Readers/RevitModelInfoReader.cs",
    "../src/EngineeringBim.Revit.Host/Commands/InspectModelCommand.cs",
    "../governance/decisions/ADR-001-015.md"
  ],
  "relatedDecisions": [
    "ADR-002"
  ],
  "relatedRecords": [],
  "relatedErrors": [],
  "relatedLessons": [],
  "relatedRegressions": []
}
```

## Conceito e aplicação

**Sete projetos significam sete módulos?** Um projeto C# organiza compilação e referências. Um módulo agrupa responsabilidades de um contexto funcional. A unidade implantada pode reunir várias bibliotecas. No Engineering-BIM, o complemento roda dentro do processo do Revit.

A solução contém quatro projetos de produção e três de testes. A funcionalidade ModelInspection reúne contrato, dados e caso de uso em Application. O leitor e o comando ficam nos projetos que integram o Revit. Essa separação técnica permite entregar o complemento em conjunto.

A ADR-002 orienta criar um módulo quando surgir seu primeiro caso de uso. Criar desde já um projeto vazio por disciplina aumentaria o número de referências a manter. A pasta de uma funcionalidade, sozinha, não comprova isolamento entre módulos. A referência da Microsoft trata de aplicações web. Aqui se aplica o princípio de separação lógica dentro de uma entrega.

## Verificação e aprendizado

Imagine uma futura consulta de quantitativos. Identifique o primeiro caso de uso e os dados de entrada antes de sugerir um novo projeto. Espera-se uma fronteira funcional explícita e uma justificativa para cada dependência. A inspeção da solução confirmou a divisão 4 + 3. A consulta é hipotética. Que necessidade justificaria uma implantação independente?

## Revisão

Em 18/12/2026, o assistente comparou a documentação da Microsoft com ADR-002 e o código local em C# 14 e .NET 10. A verificação foi documental. O exercício permanece sem execução. Revisar quando mudarem os contratos ou a organização do complemento.

- Microsoft Learn, [Common web application architectures](https://learn.microsoft.com/en-us/dotnet/architecture/modern-web-apps-azure/common-web-application-architectures), versão online consultada em 18/12/2026. Seções consultadas — What is a monolithic application? e What are layers?.
- [EngineeringBim.slnx](../../EngineeringBim.slnx)
- [GetModelInfoHandler.cs](../../src/EngineeringBim.Application/Features/ModelInspection/GetModelInfoHandler.cs)
- [RevitModelInfoReader.cs](../../src/EngineeringBim.Revit/Readers/RevitModelInfoReader.cs)
- [InspectModelCommand.cs](../../src/EngineeringBim.Revit.Host/Commands/InspectModelCommand.cs)
- [ADR-001-015.md](../../governance/decisions/ADR-001-015.md)
