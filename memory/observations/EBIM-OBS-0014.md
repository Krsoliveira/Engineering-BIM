# Observação | Volume bruto de parede com vão no IFC

## Metadados para o índice

```json
{
  "id": "EBIM-OBS-0014",
  "type": "observation",
  "path": "observations/EBIM-OBS-0014.md",
  "status": "DRAFT",
  "title": "GrossVolume de parede desconta vão até o piso e não desconta vão com peitoril",
  "stage": "VIS-004 / quantitativos IFC",
  "category": "quantitativos IFC",
  "context": "IFC4RV da V01 do piloto RES-001 R01, exportado no Revit 2026.5 com o plugin d35b62b",
  "createdOn": "2026-12-25",
  "updatedOn": "2026-12-25",
  "validity": "DRAFT",
  "tags": [
    "ifc",
    "quantitativos",
    "paredes",
    "vaos",
    "gross-volume",
    "orcamento"
  ],
  "evidence": [
    "../../sandbox/IFC-paredes-20261225/conferencia-volume-bruto.md",
    "../../sandbox/IFC-paredes-20261225/paredes.json",
    "../../sandbox/IFC-paredes-20261225/volumes.py",
    "../../sandbox/IFC-decimal-20261225-065715/VIS-004_RES-001_R01_20261225T100223Z_9a0074cec0fb4c60b63a4883b8a77947/RES-001_R01_V01.ifc"
  ],
  "relatedDecisions": [],
  "relatedRecords": [
    "EBIM-OBS-0011"
  ],
  "relatedErrors": [],
  "relatedLessons": [],
  "relatedRegressions": []
}
```

## Observação

No IFC da V01, `GrossVolume` e `GrossSideArea` das paredes não seguem uma regra única. Nos vãos que chegam à base da parede, o bruto já vem descontado. Nos vãos com peitoril, não. `NetVolume` coincide com o volume do sólido nas 14 paredes do arquivo.

| Parede | Vão, L × A (mm) | Peitoril (mm) | C × A × E (m³) | GrossVolume | NetVolume e sólido |
|---|---|---:|---:|---:|---:|
| 2982 | 800 × 1000 | 1100 | 2,1210 | 2,1210 | 2,0010 |
| 2984 | 800 × 1000 | 1100 | 2,1210 | 2,1210 | 2,0010 |
| 2985 | 1500 × 1000 e 800 × 600 | 1100 e 1500 | 2,1210 | 2,1210 | 1,8240 |
| 2983 | 860 × 2100 | 0 | 2,1210 | 1,8501 | 1,8501 |
| 3226 | 760 × 2100 | 0 | 1,1130 | 0,8736 | 0,8736 |
| 3209 | Sem vão | | 0,7980 | 0,7980 | 0,7980 |

Os 112 quantitativos de parede são idênticos no IFC original da Autodesk. O plugin não os altera.

Nas paredes de fechamento superior 9538 e 9542, sem vão, `GrossVolume` é 0,2340 m³, igual a comprimento × altura × espessura, e o sólido tem 0,2106 m³.

## Regra de uso

- Para volume líquido, usar `NetVolume`, depois de compará-lo com a geometria do arquivo.
- Não usar `GrossVolume` nem `GrossSideArea` como parede sem desconto de vãos.
- Não subtrair os vãos do bruto. Neste piloto, isso descontaria as portas duas vezes, 0,5103 m³.
- Se o critério de medição pedir a parede cheia, somar os vãos ao líquido.

## Limites

- A amostra tem duas paredes com vão até a base e três com vão de peitoril, em um único projeto e uma única versão do Revit.
- O IFC não contém IfcDoor nem IfcWindow. Porta e janela foram inferidas pelo peitoril.
- A causa no exportador da Autodesk não foi investigada.
- Os quantitativos continuam sem liberação para orçamento.
- As medidas diferem das registradas em EBIM-OBS-0011, de 23/12/2026, porque aquela conferência usou uma versão anterior do modelo piloto.

## Revisão

A conferência foi só de leitura. O IFC tem SHA-256 `B7B69132072B972C49C4D6A13FA07A4BF39D45FB96D04ABD141E085CE974105C` e permaneceu igual ao manifesto da exportação. Consulte o [relatório com o método](../../../sandbox/IFC-paredes-20261225/conferencia-volume-bruto.md). As evidências em `sandbox` são locais e não acompanham o repositório.
