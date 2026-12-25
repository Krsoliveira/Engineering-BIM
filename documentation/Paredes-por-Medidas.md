# Paredes a partir de medidas

Os comandos de Engineering BIM > Modelagem desenham paredes e vãos a partir de um arquivo de medidas, pelas regras do [ADR-030](../governance/decisions/ADR-030.md).

**Os comandos ainda não foram validados no Revit.** As quantidades não estão liberadas para orçamento e nenhuma verificação estrutural é feita.

## Como usar

1. Copie o [exemplo](../src/EngineeringBim.Revit.Host/Configuration/wall-plan.example.json) para a pasta da obra e preencha com as medidas.
2. Abra o projeto e execute **Prévia de paredes**. Ela não altera o modelo.
3. Corrija os conflitos e confira a diferença de fechamento.
4. Execute **Criar paredes** com o mesmo arquivo e confirme.
5. Revise o resultado e salve o arquivo. O plugin não salva.

## Como preencher

Todas as medidas são em milímetros.

| Campo | O que informar |
|---|---|
| `projectCode` | Código da obra. Faz parte da marca das paredes: não mude depois de criar |
| `origin` | Canto externo das primeiras linhas, em relação à origem interna do modelo |
| `baseLevel`, `phase` | Nível e fase, com o nome exato do projeto. Os dois precisam existir |
| `wallHeightMillimeters` | Altura das paredes |
| `wallTypes` | Nome e espessura total. O tipo que não existir é criado com uma camada, sem material |
| `verticalLines` | Linhas da esquerda para a direita. A primeira não tem `from` |
| `horizontalLines` | Linhas de baixo para cima. A primeira não tem `from` |
| `walls` | Código da parede, a linha onde ela fica e as linhas onde começa e termina |
| `openings` | Vãos retangulares de portas e janelas |
| `checks` | Opcional. Medidas externas totais, para conferir o fechamento |

Em uma linha, `clearMillimeters` é o vão livre medido com a trena, da face da linha `from` até a face desta. Em um vão, é a distância da face da linha `fromLine` até o início do vão, e `sillMillimeters` é o peitoril.

## O que acontece com o que já existe

| Situação | Resultado |
|---|---|
| Parede criada antes pelo plugin e igual ao arquivo | Reutilizada |
| Parede criada pelo plugin e alterada depois, no arquivo ou no modelo | Conflito |
| Outra parede reta no mesmo lugar | Conflito |
| Parede já demolida na fase informada | Não impede a criação |
| Parede criada pelo plugin e retirada do arquivo | Aviso. Ela permanece no modelo |

Com qualquer conflito, nada é criado. O plugin não altera, não move e não apaga paredes: o ajuste é manual.

## Limites

- Só paredes retas, em ângulo reto e de um pavimento por arquivo.
- Paredes curvas já existentes, portas e janelas de família não entram na comparação. Confira essas regiões na vista.
- Ponta de parede que não encontra outra do arquivo termina no eixo da linha e gera aviso.
