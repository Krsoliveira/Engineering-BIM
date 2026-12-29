# Perfil do projeto

O comando Engineering BIM > Diagnóstico > Perfil do projeto lê um arquivo JSON escolhido pela pessoa, valida os dados e compara com o modelo aberto. A consulta não altera nem salva o modelo. As regras estão no [ADR-034](../governance/decisions/ADR-034.md).

Copie o [exemplo](../src/EngineeringBim.Revit.Host/Configuration/project-profile.example.json) para a pasta da obra e troque todos os valores. **As medidas do exemplo são fictícias.**

## Alturas de cada pavimento

A lista `heights` é opcional. Um item por elemento:

| `element` | O que é |
|---|---|
| `FINISHED_FLOOR` | Piso acabado |
| `WALL_TOP` | Topo das paredes |
| `BEAM_TOP` | Topo de viga |
| `EAVES` | Beiral |
| `ROOF` | Cobertura |

| `measure` | Como o valor é lido |
|---|---|
| `PROJECT_ELEVATION` | Cota absoluta, em relação à origem do projeto |
| `ABOVE_LEVEL` | Altura acima da cota do pavimento |
| `ABOVE_FINISHED_FLOOR` | Altura acima do piso acabado do mesmo pavimento |

Exemplo fictício: pavimento na cota 3.000 mm, piso acabado 50 mm acima do nível e parede 2.500 mm acima do piso acabado. O topo da parede fica na cota 3.000 + 50 + 2.500 = 5.550 mm.

| Campo | Conteúdo |
|---|---|
| `valueMillimeters` | Valor em milímetros |
| `point` | Ponto medido, como face superior ou vértice inferior. Pedido no beiral e na cobertura |
| `source` | De onde veio a medida: prancha, levantamento, decisão |
| `revision` | Revisão da medida |
| `status` | `USER_DEFINED`, `PROVISIONAL`, `CONFIRMED` ou `NOT_APPLICABLE` |

Use `NOT_APPLICABLE`, sem valor nem `measure`, quando o elemento não existe no pavimento. O que falta gera aviso, e nada é preenchido pelo plugin.

## Comparação com o modelo

| Resultado | Significado |
|---|---|
| Confere | Diferença de até 1 mm |
| Diverge | O modelo tem outra cota, que é mostrada |
| Ausente no modelo | Não há nível com esse nome, ou não há parede ou piso nele |
| Sem cota no perfil | O perfil não informa dados suficientes |
| Não comparado | Viga, beiral e cobertura ainda não são lidos do modelo |

O nome do pavimento precisa ser igual ao do nível no Revit, sem diferenciar maiúsculas. Os limites da leitura estão no [ADR-034](../governance/decisions/ADR-034.md#limites).

## O que falta validar no Revit

O código do adaptador e do comando ainda não foi compilado com as DLLs do Revit nem executado. Em cópia autorizada, sem salvar:

- [ ] Build Release da solução completa, sem avisos.
- [ ] Obra nova com dois pavimentos: níveis, paredes e pisos iguais ao perfil aparecem como Confere.
- [ ] Mudar uma cota, uma altura de parede e um piso em mais de 1 mm: cada um aparece como Diverge, com a cota do modelo.
- [ ] Ampliação: paredes e pisos demolidos ficam de fora, e os existentes entram na comparação.
- [ ] Projeto vazio e nível com outro nome: Ausente no modelo.
- [ ] Parede com deslocamento de base, parede unida ao telhado e piso com espessura: anotar a cota lida e a cota medida em corte.
- [ ] Modelo com ponto de levantamento deslocado: a cota continua relativa à origem do projeto.
- [ ] Texto completo legível na janela com dois ou mais pavimentos.
- [ ] Modelo sem alterações pendentes depois da consulta.
