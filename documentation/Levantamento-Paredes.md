# Levantamento de paredes

O comando Engineering BIM > Quantitativos > Levantar paredes mede a área líquida das paredes de um IFC já exportado, pelo critério do [ADR-028](../governance/decisions/ADR-028.md). Ele não lê nem altera o modelo aberto.

**O resultado não está liberado para orçamento.** Falta a comparação com um levantamento manual. As paredes só são separadas por fase quando o IFC traz essa informação.

## Como usar

1. Exporte o IFC. Use um arquivo por levantamento: V01 e V02 podem repetir as mesmas paredes.
2. Copie o [exemplo de classificação](../src/EngineeringBim.Revit.Host/Configuration/wall-classification.example.json) para a pasta da obra e preencha os tipos.
3. Execute o comando e selecione o IFC, a classificação e a pasta de saída.

O nome de cada tipo é o do IFC, com a família: `Parede básica:Alvenaria 150 mm`. Na dúvida, execute uma vez e copie o nome da coluna Tipo em `resumo.csv`.

| Categoria | Efeito |
|---|---|
| `alvenaria` | Entra no total |
| `separado` | Tem subtotal próprio, fora do total de alvenaria |
| `fora` | Só aparece na memória |
| não classificado | Tipo ausente do arquivo. Fica fora do total até ser classificado |

## Arquivos gerados

Cada execução cria uma pasta nova.

| Arquivo | Conteúdo |
|---|---|
| `resumo.csv` | Subtotais por categoria, tipo, espessura e fase de criação |
| `paredes.csv` | Área líquida, conferência e fases de cada parede |
| `vaos.csv` | Largura, altura e área de cada vão |
| `levantamento.json` | Todos os dados, com os hashes do IFC e da classificação e as limitações |

## Fase das paredes

O levantamento lê a fase no conjunto `EBIM_Fase` do IFC, conforme o [ADR-029](../governance/decisions/ADR-029.md). O comando Exportar vistas grava esse conjunto e confere cada parede com o modelo. IFC exportado por versão anterior não o tem e precisa ser exportado de novo.

| Fase no resultado | Significado |
|---|---|
| Nome da fase | Fase de criação, como está no modelo |
| não informada no IFC | O IFC não traz o conjunto |
| pendente | Dado repetido, vazio ou incompleto. O motivo está em `paredes.csv` |

A fase não muda a área: toda parede continua medida, e o total de alvenaria soma todas as fases. Parede com fase de demolição fica no subtotal da fase em que foi criada. O IFC não traz a ordem das fases nem as paredes demolidas, temporárias ou futuras na fase da vista exportada. Essas paredes são contadas em `manifest.json`, na pasta da exportação.

## Quando uma parede ou vão fica pendente

- Parede com diferença maior que 0,01 m² entre `NetSideArea` e `NetVolume` dividido pela espessura fica fora do total.
- Parede sem um desses dados, ou composta por outras, também fica fora. Os valores brutos nunca substituem o líquido.
- Vão que não seja um retângulo com as medidas declaradas, ou que não atravesse a parede, fica sem área. A área líquida da parede não muda, porque ela já vem descontada.

Largura e altura do vão são as declaradas no IFC. O programa confere se o sólido tem esses dois lados, mas não qual deles é a altura. Vergas, contravergas, revestimento e perdas não são calculados.

## Validação

O IFC V01 do RES-001 R01 reproduz os valores do ADR-028: 62,318 m² de alvenaria em seis paredes, 6,982 m² de vãos e as paredes 9538 e 9542 sinalizadas. O comando foi validado em cópia no Revit 2026.5 em 25/12/2026, com os limites descritos no ADR. A separação por fase foi validada na mesma data, com fases simuladas, e os limites estão no [ADR-029](../governance/decisions/ADR-029.md). Falta a comparação com um levantamento manual.
