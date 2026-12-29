# Vistas por pavimento

O comando **Engineering BIM > Visualização > Vistas por pavimento** cria plantas, vistas 3D recortadas, cortes e elevações a partir de um arquivo JSON, pelas regras do [ADR-036](../governance/decisions/ADR-036.md).

**Situação em 29/12/2026:** implementado e coberto por testes fora do Revit. Falta a [validação no Revit](#o-que-validar-no-revit). Não use em modelo de produção antes dela.

## Como usar

1. Copie o [exemplo](../src/EngineeringBim.Revit.Host/Configuration/story-views.example.json) para a pasta da obra e troque os valores. Todos são fictícios.
2. Confira se os níveis existem no projeto. Se faltarem, use Criar níveis e plantas.
3. Execute o comando e escolha o arquivo. A janela lista o que será criado, o que já existe e os avisos.
4. Responda Sim para criar. Não, Enter e Esc não alteram o modelo.
5. Revise as vistas e salve. O plugin não salva.

## Como preencher

Medidas em milímetros. Cotas são relativas à origem do projeto, como no arquivo de níveis.

| Campo | O que é |
|---|---|
| `projectCode`, `revision` | Obra e revisão. O código faz parte da marca das vistas: se mudar, tudo é criado de novo |
| `scale` | Escala das vistas. Use 50 para 1:50 |
| `area` | Canto externo inferior esquerdo da edificação, largura (X), profundidade (Y) e margem. Com o arquivo de paredes, use a mesma origem e as medidas totais |
| `heights` | Cotas inferior e superior de cortes e elevações |
| `stories` | Um item por pavimento, com o nível e a cota dele |
| `floorPlanName`, `cutHeightMillimeters` | Nome da planta e altura do plano de corte acima do nível |
| `view3DName`, `belowLevelMillimeters` | Nome da vista 3D e quanto ela mostra abaixo do nível, para incluir o piso |
| `clipHeightMillimeters` | Altura do recorte do pavimento, acima do nível. É o topo da vista 3D e da planta |
| `sections` | Cortes. `positionMillimeters` vai da origem da área até o corte |
| `elevations` | Elevações. Exigem ao menos uma planta no arquivo |
| `lookTo` | Para onde a vista olha. `+Y` olha para o fundo: na elevação, mostra a frente |

Para repetir com uma medida nova, apague a vista no Revit e execute de novo. Vistas existentes nunca são alteradas.

## O que validar no Revit

A API do Revit não existe no CI. Compile a solução com as DLLs do Revit 2026.5 e use **cópias** descartáveis, sem salvar os originais.

| # | Passo | Resultado esperado |
|---|---|---|
| 1 | Compilar em Release e abrir o Revit | Sem erros nem avisos. O botão novo aparece com ícone |
| 2 | Cópia com dois pavimentos, arquivo com plantas, 3D, dois cortes e quatro elevações. Responder Não | Nada criado |
| 3 | Repetir e responder Sim | Dez vistas criadas. Um Desfazer remove todas |
| 4 | Conferir cada planta | Mostra só o seu pavimento, na escala e com a margem pedidas |
| 5 | Conferir cada vista 3D | Mostra só o seu pavimento, com o piso |
| 6 | Conferir cortes e elevações | Olham para o lado pedido. O corte passa na posição medida na planta. As elevações mostram a fachada inteira |
| 7 | Executar de novo, também após salvar e reabrir a cópia | Tudo "já existe", nada duplicado |
| 8 | Mudar o recorte e o nome de um corte e apagar outro | O primeiro é mantido, com a diferença mostrada. Só o apagado é recriado |
| 9 | Criar à mão uma vista com nome do arquivo, antes do comando | A manual fica igual. A nova recebe ` (Engineering BIM)` |
| 10 | Informar cota errada de um nível | Conflito, nada criado |
| 11 | Repetir 3 a 7 com um pavimento e em cópia da ampliação | Mesmos resultados. Conferir a fase das vistas |
| 12 | Ativar o compartilhamento de trabalho em uma cópia | O comando recusa |

O passo 6 é o de maior risco. Direção, plano do corte e recorte das elevações dependem de comportamento da API que a documentação não detalha. O comando relê cada vista antes de confirmar: se algo divergir, ele desfaz tudo e mostra o valor do arquivo e o do modelo. Anote essa mensagem.

## Referências da API

[ViewSection.CreateSection](https://help.autodesk.com/cloudhelp/2026/ENU/Revit-API-MainReference/files/html/d6228f68-3643-8aaf-72bb-f9a0b4125886.htm), [ElevationMarker.CreateElevationMarker](https://help.autodesk.com/cloudhelp/2026/ENU/Revit-API-MainReference/files/html/2f707487-817c-d648-4b99-559f9000f123.htm), [ElevationMarker.CreateElevation](https://help.autodesk.com/cloudhelp/2026/ENU/Revit-API-MainReference/files/html/ef15bad0-1f09-2a61-b74b-f4967137a47b.htm) e [PlanViewRange](https://help.autodesk.com/cloudhelp/2026/ENU/Revit-API-MainReference/files/html/7edc5f13-a5fa-5c7a-9a03-ac6cbed1f005.htm).
