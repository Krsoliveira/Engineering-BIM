# Comparar Qto de componentes e conjuntos com geometria independente

## Metadados para o índice

```json
{
  "id": "EBIM-LES-0013",
  "type": "lesson",
  "path": "lessons/EBIM-LES-0013.md",
  "status": "DRAFT",
  "title": "Comparar Qto de componentes e conjuntos com geometria independente",
  "stage": "VIS-004 / composição vertical RES-001",
  "category": "quantitativos IFC de cobertura",
  "context": "Revit 26.5.10.38; IFC4RV do plugin instalado; composição visual em cópia no D",
  "createdOn": "2026-12-24",
  "updatedOn": "2026-12-24",
  "validity": "DRAFT",
  "tags": [
    "revit",
    "ifc",
    "cobertura",
    "quantitativos",
    "geometria"
  ],
  "evidence": [
    "../../sandbox/RES001-alturas-20261224-055931/resultado-validacao.md",
    "../../sandbox/RES001-alturas-20261224-055931/auditoria-geometrica.json",
    "../../sandbox/RES001-alturas-20261224-055931/regressao-quantitativos-cobertura.json",
    "../../sandbox/IFC-cobertura-20261224-062417/resultado-validacao.md",
    "../../sandbox/IFC-cobertura-20261224-062417/validacao-final.json",
    "../../sandbox/IFC-cobertura-20261224-062417/regressao-quantitativos-cobertura.json",
    "../../sandbox/IFC-publicacao-20261224-064631/resultado-instalacao.md",
    "../../sandbox/IFC-publicacao-20261224-064631/validacao-final.json",
    "../../sandbox/IFC-publicacao-20261224-064631/installation-receipt.json"
  ],
  "relatedDecisions": [],
  "relatedRecords": [
    "EBIM-OBS-0011"
  ],
  "relatedErrors": [
    "EBIM-ERR-0013"
  ],
  "relatedLessons": [],
  "relatedRegressions": [
    "EBIM-REG-0013"
  ]
}
```

## Registro e verificação

A presença de IfcElementQuantity não prova correção de valores. Compare cada parte com o Body transformado para o sistema de coordenadas correto e compare o conjunto com o volume nativo. Não somar partes e conjunto duplicando quantitativos. Diferencie espessura normal da cobertura e altura vertical da extrusão. Para paredes anexadas, use os sólidos efetivos, pois BoundingBox e altura não conectada podem incluir extensão construtiva. Não liberar quantitativos para orçamento antes da reconciliação.


## Prevenção complementada após validação

Reconhecer a assinatura da falha antes de corrigir valores; não multiplicar todos os Qto por um fator global. Obter unidades do IfcProject e normalizar a direção de extrusão, distinguindo profundidade extrudada e espessura normal. Conferir GrossArea e ambos os volumes contra a geometria; recusar perfis/aberturas que o cálculo não cobre. Preservar IFC bruto e registrar os valores antes/depois, calculando hashes após o pós-processamento. Provar que somente quantitativos mudaram e testar repetição sem novas alterações. Não somar o contêiner com seus componentes nem inventar um Qto ausente no schema. O candidato cobre a dupla conversão em extrusões poligonais sem aberturas; outros cenários exigem validação própria.


## Publicação e instalação padrão validadas em 24/12/2026

Publicação e instalação confirmadas pelo PR #41, commit de código 92b8ad4. A versão padrão foi revalidada em nova cópia/sessão no Revit; caminho, hashes e versão informativa das DLLs conferiram. A regressão de quantitativos passou novamente. O CI de PR e main passou, incluindo SBOM. A teoria LF/CRLF também passou no CI. Estados VALIDATED/PASSED limitados aos cenários documentados; validade DRAFT mantida.

Testes locais finais: 139 passaram sem ignorados. CI: 137 passaram e dois testes com IFCs privados foram ignorados; ambos passaram localmente. IA Memory com 87 registros e validador pausado. Evidências: [resultado-instalacao.md](../../../sandbox/IFC-publicacao-20261224-064631/resultado-instalacao.md). A pendência de instalar a correção descrita nas seções históricas anteriores está resolvida.
