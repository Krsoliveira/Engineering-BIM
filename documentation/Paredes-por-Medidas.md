# Paredes, pisos, portas e janelas a partir de medidas

Os comandos de Engineering BIM > Modelagem desenham paredes, vãos, pisos, portas e janelas a partir de um arquivo de medidas, pelas regras do [ADR-030](../governance/decisions/ADR-030.md), nos pisos do [ADR-032](../governance/decisions/ADR-032.md) e, nas portas e janelas, do [ADR-035](../governance/decisions/ADR-035.md), ainda proposto. O arquivo pode ser uma planilha do Excel ([ADR-031](../governance/decisions/ADR-031.md)) ou JSON.

Os comandos foram testados no Revit 2026.5 em 25/12/2026, em projeto novo e em cópias, antes da inclusão das portas e janelas de família, que ainda não foram testadas no Revit. As quantidades não estão liberadas para orçamento e nenhuma verificação estrutural é feita.

## Como usar

1. Copie a [planilha em branco](../src/EngineeringBim.Revit.Host/Configuration/medidas-modelo.xlsx) para a pasta da obra, preencha e salve. O [exemplo](../src/EngineeringBim.Revit.Host/Configuration/medidas-exemplo.xlsx) mostra uma casa completa.
2. Abra o projeto e execute **Prévia de paredes**. Ela não altera o modelo.
3. Corrija os conflitos e confira a diferença de fechamento.
4. Execute **Criar paredes e pisos** com o mesmo arquivo e confirme.
5. Revise o resultado e salve o arquivo. O plugin não salva.

## A planta da prévia

Prévia de paredes e a confirmação de Criar paredes e pisos mostram a casa desenhada ao lado do resumo. O desenho usa a mesma geometria da criação.

| No desenho | Significado |
|---|---|
| Letras em cima e números à esquerda | Linhas do arquivo |
| Parede escura, clara ou vermelha | A criar, reutilizada ou em conflito. A legenda mostra as que aparecem |
| Vão laranja | Vai até o piso (peitoril zero) |
| Vão azul | Tem peitoril |
| Vão com fundo amarelo | Recebe porta ou janela de família |
| Vão com fundo vermelho | Porta ou janela em conflito |
| Área e borda verdes | Contorno dos pisos, quando o arquivo tem pisos |

Confira se cada espaço tem porta: o plugin não avisa quando falta. Se as medidas não permitem calcular a casa, a janela mostra só os erros. Só o botão **Criar paredes e pisos** confirma; Não, Enter, Esc e fechar a janela não criam nada.

A janela não foi testada com zoom do Windows em 150% nem com dois monitores.

## Como preencher a planilha

A aba Leia-me explica o preenchimento e a aba Desenho mostra como dar nome às linhas. Escreva só nas células amarelas.

- Medidas em milímetros, digitadas como número. Texto como "2.860" ou "90 mm" é recusado, porque o ponto pode ser milhar ou decimal.
- Fórmulas são aceitas pelo resultado que o Excel salvou.
- Não mude nomes de abas nem títulos, e não anote ao lado das tabelas. Abas extras são ignoradas.
- Tire as medidas totais por fora, com a trena. Somar as medidas internas não revela erro.
- O plugin lê a última versão salva, mesmo com o arquivo aberto, e mostra a hora em que ela foi salva. Ele nunca altera a planilha.

Os problemas aparecem com a aba e a célula, como `Linhas!E4`. São recusados `.xls`, `.xlsm`, arquivo com senha, arquivo acima de 5 MB e aba com mais de 1.000 linhas preenchidas.

## Pisos

A aba **Pisos** é opcional. Sem ela, ou com ela vazia, nenhum piso é criado e a prévia informa isso.

| Coluna | O que informar |
|---|---|
| Piso | Código do piso, como `L1`. Não mude depois de criar |
| Tipo de piso | Nome do tipo no Revit. O que não existir é criado com uma camada, sem material |
| Espessura (mm) | Espessura total |
| Contorno | Só `Face externa das paredes` |
| Topo em relação ao nível (mm) | 0 deixa a face superior no nível. Valor negativo a deixa abaixo. Positivo é recusado |

Todos os campos da linha são obrigatórios. Dois pisos podem ficar um sobre o outro, como laje e contrapiso, mas não ocupar a mesma altura.

O contorno vem das paredes do arquivo, até a face externa, e passa por baixo delas. Portas e vãos não o interrompem. Se ele não fechar, nada é criado e a janela mostra as paredes com ponta solta.

Antes de confirmar, confira na prévia:

- **Área e desenho:** uma parede externa esquecida pode passar, com área menor, se o contorno ainda fechar por dentro.
- **Espaços fechados:** um pátio descoberto também recebe piso.

Para acrescentar pisos a uma casa já criada pelo plugin, inclua a aba Pisos no mesmo arquivo e execute de novo. As paredes são reutilizadas.

## Portas e janelas

A aba **Esquadrias** é opcional. Ela diz qual família do Revit entra em cada vão. O vão sem linha nessa aba fica vazio.

| Coluna | O que informar |
|---|---|
| Vão | Código de um vão da aba Vãos |
| Família | Nome da família, igual ao do Navegador de projeto |
| Tipo | Nome do tipo dessa família |

Antes de executar, carregue as famílias no projeto. O plugin não carrega nem escolhe famílias. A largura e a altura do tipo precisam ser iguais às do vão, com tolerância de 1 mm. A posição e o peitoril vêm da aba Vãos.

Depois de criar:

- **Confira o sentido de abertura** na planta e inverta as que precisarem. O arquivo não informa o sentido, e inverter não gera conflito.
- **Confira a posição** da primeira inserção de cada família. O plugin supõe que o ponto de inserção é o centro da largura.
- **Leia os avisos de recorte.** Eles aparecem quando a parede perde uma área diferente da soma dos vãos.

Para colocar esquadrias em uma casa que já tem vãos vazios criados pelo plugin, apague no Revit só os vãos que vão receber esquadria, preencha a aba e execute de novo. As paredes são reutilizadas. Sem apagar, a prévia aponta conflito.

## Como preencher o JSON

O [exemplo em JSON](../src/EngineeringBim.Revit.Host/Configuration/wall-plan.example.json) descreve a mesma casa da planilha de exemplo.

Todas as medidas são em milímetros.

| Campo | O que informar |
|---|---|
| `projectCode` | Código da obra. Identifica as paredes criadas: não mude depois de criar |
| `origin` | Canto externo das primeiras linhas, em relação à origem interna do modelo |
| `baseLevel`, `phase` | Nível e fase, com o nome exato do projeto. Os dois precisam existir |
| `wallHeightMillimeters` | Altura das paredes |
| `wallTypes` | Nome e espessura total. O tipo que não existir é criado com uma camada, sem material. A prévia recusa espessura menor que a aceita pelo Revit |
| `verticalLines` | Linhas da esquerda para a direita. A primeira não tem `from` |
| `horizontalLines` | Linhas de baixo para cima. A primeira não tem `from` |
| `walls` | Código da parede, a linha onde ela fica e as linhas onde começa e termina. O parâmetro Marca recebe obra e código, como `CASA-42-C1` |
| `openings` | Vãos retangulares de portas e janelas |
| `floors` | Opcional. Pisos, com os mesmos dados da aba Pisos. Veja o exemplo |
| `inserts` | Opcional. Portas e janelas: `opening`, `family` e `type`, com os mesmos dados da aba Esquadrias |
| `checks` | Opcional. Medidas externas totais, para conferir o fechamento |

Em uma linha, `clearMillimeters` é o vão livre medido com a trena, da face da linha `from` até a face desta. Em um vão, é a distância da face da linha `fromLine` até o início do vão, e `sillMillimeters` é o peitoril.

## O que acontece com o que já existe

| Situação | Resultado |
|---|---|
| Parede criada antes pelo plugin e igual ao arquivo | Reutilizada |
| Parede criada pelo plugin e alterada depois, no arquivo ou no modelo | Conflito |
| Outra parede reta no mesmo lugar | Conflito |
| Parede já demolida na fase informada | Não impede a criação |
| Piso criado antes pelo plugin e igual ao arquivo | Reutilizado |
| Piso criado pelo plugin e alterado depois | Conflito |
| Outro piso no mesmo lugar e na mesma altura | Conflito |
| Tipo de piso com o mesmo nome e outra espessura | Conflito |
| Vão vazio no lugar de uma porta ou janela do arquivo | Conflito. Apague o vão no Revit |
| Porta ou janela criada antes pelo plugin e igual ao arquivo | Reutilizada, mesmo que o sentido tenha sido invertido |
| Porta ou janela criada pelo plugin e alterada depois | Conflito |
| Outra porta ou janela no mesmo lugar | Conflito |
| Família ou tipo que não está no projeto, ou com outra medida | Conflito |
| Parede, piso, porta ou janela criado pelo plugin e retirado do arquivo | Aviso. Ele permanece no modelo |

Com qualquer conflito, nada é criado. O plugin não altera, não move e não apaga paredes, pisos, portas nem janelas: o ajuste é manual. Um só Desfazer remove tudo o que o comando criou.

Quando tudo já existe, a janela ainda pede confirmação. Confirmar não muda nada.

## Limites

- O Revit decide qual parede ocupa cada canto. A área de cada parede pode variar, mas o total não mudou nos testes.
- Dois pavimentos da mesma obra com os mesmos códigos repetem a Marca e geram um aviso do Revit. Use códigos diferentes por pavimento.
- Só paredes retas, em ângulo reto e de um pavimento por arquivo.
- Paredes curvas já existentes não entram na comparação. Portas e janelas de outras origens só são comparadas no lugar das que o arquivo pede. Confira essas regiões na vista.
- Famílias com largura ou altura por instância são recusadas.
- Um piso por contorno, plano e no nível de base ou abaixo dele. Piso por ambiente, inclinação, furos, várias camadas, calçada e fundação ficam de fora.
- Se um piso existente tiver curvas, a comparação usa o retângulo que o envolve e pode apontar conflito a mais.
- Ponta de parede que não encontra outra do arquivo termina no eixo da linha e gera aviso.
