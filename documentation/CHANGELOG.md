# Engineering-BIM | Histórico de entregas

## 29/12/2026 — Portas e janelas de família nos vãos (em revisão)

Com a aba opcional Esquadrias na planilha, ou o campo `inserts` no JSON, Criar paredes e pisos insere a porta ou janela de família informada para cada vão, conforme o [ADR-035](../governance/decisions/ADR-035.md), ainda proposto. A família precisa estar no projeto e ter as medidas do vão. Vão vazio já criado é conflito, e o plugin não o apaga. O sentido de abertura fica para conferência. Arquivos sem esquadrias continuam funcionando como antes. Nenhuma dependência nova.

Conferido por testes automatizados do núcleo. O adaptador ainda não foi compilado com as bibliotecas do Revit nem testado no programa.

## 25/12/2026 — Distribuição com os ícones instalada

A distribuição `icones-1115a70`, gerada da main no commit 1115a70, foi instalada como padrão no Revit 2026, com backup do manifesto e recibo. Ela substitui a `pisos-a2c086b`, mantida para restauração. Em cópia de um projeto de teste de 42 m², os onze ícones apareceram no tema escuro, o Model Inspector e o Inventário de níveis abriram e a prévia mostrou 9 paredes, 10 vãos, 2 pisos e o contorno de 41,870 m² sem alterar o modelo. As DLLs Host, Application e Revit vieram da pasta nova, com hashes corretos; a Domain não foi carregada pelos comandos executados. A cópia foi fechada sem salvar. Os demais comandos não foram repetidos nessa conferência. Não foi concedida confiança permanente.

## 25/12/2026 — Ícones nos botões do Revit

Os onze botões da aba Engineering BIM ganham ícones próprios, com uma cor por painel e versões para os temas claro e escuro. Antes, sem imagem, o espaço do ícone ficava vazio. Os nomes passam a ocupar duas linhas. Os comandos não mudam. Nenhuma dependência nova.

Conferido por testes automatizados e no Revit 2026, em cópia de um projeto de teste: os onze ícones apareceram no tema escuro e trocaram junto com o tema, com o programa aberto, na ida para o claro e na volta. O botão Model Inspector abriu normalmente; os outros dez não foram clicados. Não foram vistos os ícones pequenos nem a troca pela tela de Opções. Nesta entrega, os ícones ainda não faziam parte da versão instalada.

## 25/12/2026 — Distribuição com os pisos instalada

A distribuição `pisos-a2c086b`, gerada da main no commit a2c086b, foi instalada como padrão no Revit 2026, com backup do manifesto e recibo. Ela substitui a `planilha-medidas-d675541`, mantida para restauração. Em cópia de um projeto de teste de 42 m², a prévia listou os três erros de uma planilha na aba Pisos, com a célula, e mostrou o contorno de 41,870 m² de um arquivo correto em JSON. Criar paredes e pisos criou 9 paredes, 10 vãos e 2 pisos sem avisos, a repetição da prévia reutilizou tudo e as paredes antigas ficaram iguais. Vistas V01 / V02 atualizou as duas vistas e Levantar paredes repetiu os 89,842 m² em um IFC já exportado. As DLLs Host, Application, Domain e Revit vieram da pasta nova, com hashes corretos, e a cópia foi fechada sem salvar. Os demais comandos não foram repetidos nessa conferência. Não foi concedida confiança permanente.

## 25/12/2026 — Pisos a partir das paredes

O botão Criar paredes passa a se chamar Criar paredes e pisos. Com a aba opcional Pisos na planilha, ou o campo `floors` no JSON, ele cria também os pisos pelo contorno externo das paredes, conforme o [ADR-032](../governance/decisions/ADR-032.md). Tipo, espessura e altura são informados no arquivo. A prévia mostra o contorno, a área e o número de espaços fechados. Arquivos sem pisos continuam funcionando como antes. Nenhuma dependência nova.

Aprovado no Revit 2026.5 com o pacote de teste do commit `abf7cab`, em projeto novo e em cópia. A casa de exemplo saiu com 9 paredes, 10 vãos e 2 pisos de 41,870 m², sem avisos, e um Desfazer removeu tudo. Repetir reutilizou os elementos, inclusive depois de salvar e reabrir. Conflitos e erros não criaram nada, e as paredes que já existiam na cópia ficaram iguais.

Não foram conferidos o IFC e as imagens com pisos criados pelo botão. Nesta entrega, os pisos ainda não faziam parte da versão instalada.

## 25/12/2026 — Distribuição com a planilha de medidas e a planta instalada

A distribuição `planilha-medidas-d675541`, gerada da main no commit d675541, foi instalada como padrão no Revit 2026, com backup do manifesto e recibo. Ela substitui a `paredes-medidas-7e94eb7`, mantida para restauração. Em cópia de um projeto de teste de 42 m², a prévia listou os quatro erros de uma planilha com a aba e a célula e desenhou a planta de uma planilha correta. Criar paredes criou 9 paredes e 8 vãos sem avisos, com 108,298 m², a repetição da prévia reutilizou as 9 e as paredes antigas ficaram iguais. Vistas V01 / V02 atualizou as duas vistas e Levantar paredes repetiu os 89,842 m² em um IFC já exportado. As DLLs Host, Application, Domain e Revit vieram da pasta nova, com hashes corretos, e a cópia foi fechada sem salvar. Os demais comandos não foram repetidos nessa conferência. Não foi concedida confiança permanente.

## 25/12/2026 — Medidas das paredes em planilha

Prévia de paredes e Criar paredes passam a aceitar uma planilha `.xlsx`, conforme o [ADR-031](../governance/decisions/ADR-031.md), além do JSON, que não muda. Cada erro de preenchimento informa a aba e a célula. A prévia mostra o nome do arquivo e a hora em que foi salvo. A distribuição passa a levar uma planilha em branco e um exemplo. Nenhuma dependência nova.

Aprovado no Revit 2026.5 com o pacote de teste do commit `cff573c`, em projeto novo e em cópia. Uma casa com paredes de 200 e 120 mm, descrita na planilha, saiu com 9 paredes, 8 vãos, nenhum aviso e os 108,298 m² calculados antes. As mesmas medidas em JSON reutilizaram as 9 paredes. Com a planilha aberta no Excel, valeu a última versão salva. As paredes que já existiam na cópia ficaram iguais.

Não foram testadas planilhas salvas pelo Google Planilhas ou pelo LibreOffice. Nesta entrega, a planilha ainda não fazia parte da versão instalada.

## 25/12/2026 — Planta na prévia e na confirmação de paredes

Prévia de paredes e Criar paredes passam a mostrar a casa desenhada ao lado do resumo, com linhas, códigos, vãos, medidas totais e as paredes a criar, reutilizadas ou em conflito. O desenho usa a mesma geometria que cria as paredes. As regras do [ADR-030](../governance/decisions/ADR-030.md), o arquivo de medidas e a criação não mudam.

A janela foi aprovada no Revit 2026.5, no mesmo teste da planilha: Não, Enter, Esc e fechar não criaram nada. Não foi testada com zoom de 150% nem com dois monitores. Nesta entrega, a janela ainda não fazia parte da versão instalada.

## 25/12/2026 — Distribuição com a criação de paredes por medidas instalada

A distribuição `paredes-medidas-7e94eb7`, gerada da main no commit 7e94eb7, foi instalada como padrão no Revit 2026, com backup do manifesto e recibo. Ela substitui a `enquadramento-74a452e`, mantida para restauração. Em cópia de um projeto de teste de 42 m², Criar paredes criou 9 paredes e 10 vãos sem avisos, a repetição reutilizou as 9 e as paredes antigas ficaram iguais. A prévia explicou os conflitos de um arquivo com erros, Vistas V01 / V02 atualizou as duas vistas e Levantar paredes repetiu os 89,842 m² em um IFC já exportado. As DLLs Host, Application, Domain e Revit vieram da pasta nova, com hashes corretos, e a cópia foi fechada sem salvar. Os demais comandos não foram repetidos nessa conferência. Não foi concedida confiança permanente.

## 25/12/2026 — Teste no Revit e ajustes de Prévia de paredes e Criar paredes

Os dois comandos foram aprovados no Revit 2026.5, com o pacote de teste do commit `a77ecae`. A casa de 42 m² saiu com 9 paredes, 10 vãos e 89,842 m² de alvenaria medidos no IFC. Repetir não duplicou, um só Desfazer removeu tudo, uma falha provocada não deixou nada no modelo e as paredes existentes das cópias ficaram iguais.

O teste gerou três ajustes: a prévia recusa espessura menor que a aceita pelo Revit, o parâmetro Marca recebe obra e código, como `CASA-42-C1`, e a prévia informa que nada é criado enquanto houver conflitos. Os três foram conferidos no Revit em seguida, com o pacote de teste do commit `707eb3b`: 0,5 mm é recusado, 0,8 mm é criado e duas casas com os mesmos códigos não repetem a Marca.

Nesta entrega, os comandos ainda não faziam parte da versão instalada.

## 25/12/2026 — Comandos Prévia de paredes e Criar paredes

O painel Modelagem ganha dois comandos. Prévia de paredes compara um arquivo de medidas com o projeto aberto, sem alterá-lo. Criar paredes cria as paredes, os vãos retangulares e os tipos que faltam em uma só transação e relê o modelo antes de confirmar. Com qualquer conflito, nada é criado, e paredes existentes nunca são alteradas. O uso está no [guia](Paredes-por-Medidas.md) e as regras, no [ADR-030](../governance/decisions/ADR-030.md), agora aceito.

Nesta entrega os comandos ainda não tinham sido executados no Revit.

## 25/12/2026 — Núcleo para criar paredes a partir de medidas

O núcleo lê um arquivo JSON com linhas de parede e vãos livres, calcula os eixos, recusa medidas inconsistentes e compara o resultado com o modelo, conforme o [ADR-030](../governance/decisions/ADR-030.md). Uma casa de 42 m² descrita só pelas medidas internas reproduz os 89,842 m² de alvenaria já conferidos no Revit.

Ainda não há botão nem escrita no modelo. Os 325 testes locais passaram, nenhum ignorado. Nada foi executado no Revit.

## 25/12/2026 — Distribuição com o enquadramento das imagens instalada

A distribuição `enquadramento-74a452e`, gerada da main no commit 74a452e, foi instalada como padrão no Revit 2026, com backup do manifesto e recibo. Ela substitui a `aviso-a5eeb4b`, mantida para restauração. Em cópia do RES-001, Vistas V01 / V02 atualizou as duas vistas e a repetição não alterou nada. A exportação saiu com os níveis ocultos e com PNGs idênticos aos da validação anterior, e o levantamento da V01 repetiu os 62,318 m². As DLLs Host, Application, Domain e Revit vieram da pasta nova, com hashes corretos, e a cópia foi fechada sem salvar. Os demais comandos não foram repetidos nessa conferência. Não foi concedida confiança permanente.

## 25/12/2026 — Enquadramento das imagens V01 e V02

As vistas V01 e V02 passam a ocultar os níveis. As linhas de nível, maiores que a casa, definiam o tamanho da imagem: em um projeto de teste de 42 m², a casa ocupava 20% x 23% da V02. Vistas gerenciadas já existentes são atualizadas na próxima execução de Vistas V01 / V02; vistas manuais não mudam. O manifesto ganha o campo `levelsHidden`; os campos existentes não mudam.

O verificador passa a tratar conteúdo pequeno demais e a usar a cor de fundo definida no Revit, em vez de supor que os cantos da imagem são fundo.

Os 277 testes locais passaram, nenhum ignorado. Em cópias do projeto de teste e do RES-001 no Revit 2026.5, pelos botões do plugin, a primeira execução de Vistas V01 / V02 atualizou as duas vistas e a segunda não alterou nada. As imagens saíram centradas, com o fundo correto e sem linhas de nível. O conteúdo dos IFCs não mudou e os levantamentos repetiram 96,121 m² e 62,318 m². As cópias foram fechadas sem salvar. Não foram testados a criação das vistas do zero com esta versão, vistas com fundo próprio, eixos, planos de referência e CAD distante. A instalação está na entrega acima.

## 25/12/2026 — Distribuição com o aviso de coberturas e pisos instalada

A distribuição `aviso-a5eeb4b`, gerada da main no commit a5eeb4b, foi instalada como padrão no Revit 2026, com backup do manifesto e recibo. Ela substitui a `fase-4b76859`, mantida para restauração. Em cópia do RES-001, a exportação com as fases originais e com fases simuladas mostrou as contagens esperadas, com o texto dos pisos corrigido, e o levantamento da V01 repetiu os 62,318 m². As DLLs Host, Application, Domain e Revit vieram da pasta nova, com hashes corretos, e a cópia foi fechada sem salvar. Os demais comandos não foram repetidos nessa conferência. Não foi concedida confiança permanente.

## 25/12/2026 — Aviso de coberturas e pisos fora do IFC pela fase

A exportação passa a informar, antes e depois, as coberturas e os pisos que a fase da vista deixa fora do IFC. O manifesto ganha o campo `elementPhases`; os campos existentes não mudam. O conteúdo do IFC é o mesmo. Regras e limites no [ADR-029](../governance/decisions/ADR-029.md).

Os 267 testes locais passaram, nenhum ignorado. O aviso foi validado em cópia do RES-001 no Revit 2026.5, com as fases originais e em dois cenários simulados. A cópia foi fechada sem salvar e o manifesto foi restaurado. A concordância do texto dos pisos foi corrigida depois do teste. A instalação está na entrega acima.

## 25/12/2026 — Distribuição com a fase das paredes instalada

A distribuição `fase-4b76859`, gerada da main no commit 4b76859, foi instalada como padrão no Revit 2026, com backup do manifesto e recibo. Ela substitui a `paredes-538d6a5`, mantida para restauração. Em cópia do RES-001, a exportação gravou a fase nas 14 paredes de cada IFC, e o levantamento da V01 repetiu os 62,318 m², agora em "Construção nova". As DLLs Host, Application, Domain e Revit vieram da pasta nova, com hashes corretos, e a cópia foi fechada sem alterações. Os demais comandos não foram repetidos nessa conferência. Não foi concedida confiança permanente.

## 25/12/2026 — Fase das paredes na exportação IFC

A exportação grava a fase de criação e a de demolição de cada parede, relê o IFC e termina com erro se alguma fase não conferir com o modelo. Antes de confirmar, mostra a fase de cada vista e as paredes que ficarão fora. As omitidas são registradas no manifesto e no relatório. Regras no [ADR-029](../governance/decisions/ADR-029.md).

Os 258 testes locais passaram, nenhum ignorado. A exportação e o levantamento por fase foram validados em cópia do RES-001 no Revit 2026.5, com as fases originais e com fases simuladas. A cópia foi fechada sem salvar e o manifesto foi restaurado. A instalação está na entrega acima.

O teste mostrou que o aviso conta só paredes: cobertura e piso fora do IFC pela fase não são informados. Detalhes e limites no ADR-029.

## 25/12/2026 — Levantamento de paredes por fase

O levantamento passa a ler a fase de criação e a de demolição no conjunto `EBIM_Fase` do IFC e separa os subtotais pelo nome da fase de criação, conforme o [ADR-029](../governance/decisions/ADR-029.md). Parede sem fase ou com fase pendente continua medida. No piloto, os 62,318 m² não mudam.

Os 240 testes locais passaram, nenhum ignorado. A validação no Revit e a instalação estão nas entregas acima.

## 25/12/2026 — Distribuição com o levantamento de paredes instalada

A distribuição `paredes-538d6a5`, gerada da main no commit 538d6a5, foi instalada como padrão no Revit 2026, com backup do manifesto e recibo. Ela substitui a `escrita-adr027-f66d827`, mantida para restauração. Em cópia do RES-001, o levantamento de paredes repetiu os 62,318 m² e o inventário de níveis funcionou. As DLLs Host, Application, Domain e Revit vieram da pasta nova, com hashes corretos, e a cópia foi fechada sem alterações. Os demais comandos não foram repetidos nessa conferência. Não foi concedida confiança permanente.

## 25/12/2026 — Levantamento de paredes pelo IFC

O comando [Levantar paredes](Levantamento-Paredes.md) aplica o ADR-028 a um IFC exportado e grava a memória de cálculo em JSON e CSV. No piloto, reproduz os 62,318 m² de alvenaria e sinaliza as paredes 9538 e 9542. O leitor de IFC da correção da cobertura foi separado para uso comum, e o IFC corrigido continua idêntico byte a byte.

Os 230 testes locais passaram, nenhum ignorado. O IFC não informa a fase, e os resultados saem como não liberados para orçamento.

O comando foi validado em cópia do RES-001 no Revit 2026.5: medição, repetição, cancelamento, tipo sem classificação, entradas inválidas e IFC exportado na mesma sessão. A cópia foi fechada sem alterações, o RVT original foi preservado e o manifesto foi restaurado. Os limites estão no [ADR-028](../governance/decisions/ADR-028.md).

## 25/12/2026 — Critério de medição das paredes

O ADR-028 define a área líquida, com desconto de todos os vãos, como critério padrão de medição da alvenaria. No piloto, as seis paredes de 150 mm somam 62,318 m². Nenhum código mudou, e os quantitativos continuam sem liberação para orçamento. O caderno vigente do SINAPI ainda precisa ser conferido.

## 25/12/2026 — Distribuição com as regras de escrita instalada

A distribuição `escrita-adr027-f66d827`, gerada da main no commit f66d827, foi instalada como padrão no Revit 2026, com backup do manifesto e recibo. Ela substitui a `vis-004-decimal-d35b62b`, mantida para restauração. Em cópia do RES-001, o inventário de níveis carregou as DLLs Host, Application e Revit da pasta nova, com hashes corretos, e a cópia foi fechada sem alterações. Não foi concedida confiança permanente.

A criação de níveis e as vistas não foram repetidas com esse pacote: foram validadas no mesmo dia com o pacote da branch, de código-fonte idêntico. Os 167 testes locais passaram, nenhum ignorado.

## 25/12/2026 — Regras de escrita nos comandos de níveis e vistas

A criação de níveis e a geração de V01 e V02 passaram a recusar modelo com compartilhamento de trabalho ou com transação aberta, a conferir a reversão após falha e a mostrar os avisos do Revit no resultado. A exportação, os contratos JSON e a prévia de níveis não mudaram. Os 167 testes locais passaram, nenhum ignorado. A instalação está na entrada acima.

Os dois comandos foram validados em cópias do RES-001 no Revit 2026.5: criação, repetição, conflito, reversão após cota extrema e recusa de modelo compartilhado. As cópias foram fechadas sem salvar, o RVT original foi preservado e o manifesto foi restaurado. A recusa com transação aberta, a falha na própria reversão e a lista de avisos foram demonstradas só pelos testes automatizados.

## 25/12/2026 — ADRs sobre unidades e escrita no modelo

O ADR-026 define milímetros nos contratos de cotas e metros nos cálculos. O ADR-027 define classes e regras para comandos que gravam no modelo. Os dois foram aceitos. Nenhum código mudou nessa entrega; os ajustes exigidos pelo ADR-027 estão na entrada acima.

## 25/12/2026 — Regra de uso do volume das paredes no IFC

A conferência da V01 do RES-001 mostrou que o volume bruto das paredes já desconta vãos até o piso, mas não vãos com peitoril. O volume líquido coincide com a geometria nas 14 paredes. A regra de uso foi documentada e o fato registrado em EBIM-OBS-0014; o IA Memory passa a ter 113 registros. Nenhum código mudou, e os quantitativos continuam sem liberação para orçamento.

## 25/12/2026 — Distribuição com ponto decimal instalada

A distribuição `vis-004-decimal-d35b62b`, gerada da main no commit d35b62b, foi validada em cópia do RES-001 no Revit 2026.5 e instalada como padrão, com backup do manifesto e recibo. Em duas exportações, V01 e V02 diferiram da referência de 24/12/2026 só em três linhas de data e identificador de versão, e os PNGs foram idênticos. O RVT original foi preservado e não foi concedida confiança permanente.

O piloto não tem valor inteiro nos quantitativos corrigidos, então a correção do PR #44 segue demonstrada pelos testes de EBIM-REG-0015. A leitura em validador IFC rigoroso continua pendente. Os 142 testes locais passaram, nenhum ignorado.

## 24/12/2026 — Registros da VIS-003 e continuidade

O PR #46 integrou ao IA Memory 22 registros da VIS-003 que só existiam em uma cópia local. Oito receberam novos IDs, porque a main já usava os números originais. O total passou a 112 registros. Estado, roadmap e situação dos ADRs foram revisados sobre a main, e as entradas da VIS-003 abaixo foram recuperadas da mesma cópia.

## 24/12/2026 — Ponto decimal nos quantitativos IFC corrigidos

A correção dos quantitativos de cobertura passou a gravar todo número REAL com ponto decimal, como exige o formato STEP. O cálculo não mudou. Três testes novos falharam antes da correção e passaram depois; os 142 testes locais passaram, nenhum ignorado. Issue #43, PR #44.

Nesta data, a validação no Revit e em leitor IFC rigoroso estava pendente; ver a entrada de 25/12/2026. O plugin instalado só recebe a correção em nova distribuição. O erro, a lição e a regressão estão em EBIM-ERR/LES/REG-0015, e o IA Memory passa a ter 90 registros.

## 24/12/2026 — Correção IFC publicada e plugin padrão validado

O PR #41 integrou a reconciliação dos quantitativos de partes extrudadas de cobertura, preservando IFC bruto, geometria e GUIDs. A distribuição vis-004-roof-92b8ad4 foi registrada como padrão e validada em nova sessão Revit com cópia do RES-001, sem salvar ou alterar o original. V01/V02 passaram nas auditorias independentes; áreas e volumes conferiram com a geometria e o volume nativo.

139 testes locais passaram, e o CI aprovou testes e SBOM. O teste de abertura foi tornado independente de LF/CRLF após falha detectada pelo CI. IA Memory atualizado com evidências e 87 registros. A correção mantém escopo restrito às geometrias documentadas.


## 22/12/2026 — Perfil de projeto e regras municipais

Integrados o perfil JSON de projeto (PR #39) e a consulta de regras municipais (PR #40), ambos somente leitura. O perfil foi validado no Revit 2026.5 em cópias de obra nova e de ampliação. A consulta municipal foi validada só em obra nova, com perfil fictício. Nenhuma regra municipal real foi cadastrada.

## 21/12/2026 — Criação de níveis e plantas

Implementado comando com prévia, confirmação e transação. Em cópia descartável do RES-001, a compilação final passou na criação, repetição sem duplicatas, rejeição de conflito e reversão após cota extrema. Os dois erros descobertos foram registrados no IA Memory com lições e regressões manuais. O RVT foi fechado sem salvar e o manifesto restaurado.

## 21/12/2026 — Inventário, prévia e roadmap de arquitetura

O inventário de níveis e a prévia foram integrados pelos PRs 20 e 36. A prévia foi validada em cópia RES-001 com um pavimento, dois pavimentos simulados e conflito de cota. A compilação Release passou sem avisos e 115 testes locais passaram. As issues 21 a 35 organizam as trilhas de arquitetura e engenharia.

## 21/12/2026 — IFC, continuidade e protocolo de arquivos

A correção IFC passou na exportação do piloto V01 e V02. O plugin validado foi registrado no perfil local do Revit 2026. Os 102 testes passaram com IFC de referência e o CI aprovou o commit aa814aa.

A revisão de continuidade atualizou o estado da VIS-004 e dos ADRs. O protocolo sintético de arquivos bloqueados passou. EBIM-ERR-0004 permanece em investigação quanto à causa histórica.

## 21/12/2026 — Integração e inspeção IFC

O PR 18 foi integrado à main após o CI passar. As cópias IFC do piloto foram abertas no BonsaiViewer. A V01 exibiu a cobertura e a V02 mostrou as paredes internas com a cobertura oculta. A seleção de uma parede em cada arquivo exibiu atributos e propriedades. Os hashes das cópias foram preservados. A comparação dimensional independente permanece pendente.

## VIS-004.B — Implementação local da exportação

Preparados o comando de exportação PNG e IFC4 Reference View, a configuração, os testes portáteis e a documentação. A compilação Release terminou sem erros ou avisos. Os 74 testes portáteis passaram no clone isolado. A exportação real e a conferência geométrica no Revit seguem pendentes de autorização.

## VIS-003 — Inspeção visual com DWG carregado

No Revit 2026.5, a cópia descartável abriu com o DWG no caminho esperado. A V01 mostrou a axonométrica com cobertura verde. A V02 mostrou o mobiliário na vista superior sem cobertura. A API confirmou o estilo Sombreado com arestas.

A consulta retornou duas entradas NotFound sem caminho. Naquela inspeção, a identidade e o efeito dessas entradas permaneciam desconhecidos. O diagnóstico posterior identificou as tabelas de notas-chave e de códigos de montagem, ambas sem caminho. Não foram encontrados valores nesses parâmetros nem etiquetas de nota-chave na cópia. O RVT foi fechado sem salvar e os hashes dos originais e do manifesto restaurado conferiram. O IA Memory recebeu a sessão, o acerto e a observação. O protocolo da referência CAD permanece planejado.

O relatório da inspeção é evidência local e não está no repositório.

## VIS-003 — Validação funcional de nomes e estilo

Ajustada a resolução de nomes para preservar vistas manuais e manter nomes alternativos estáveis. As vistas gerenciadas usam Sombreado com arestas. A compilação Release passou sem avisos ou erros e os 44 testes portáteis passaram.

No Revit 2026.5, o validador em cópia descartável confirmou conflitos, estilos, orientação, cobertura, atualização e repetição. O comando real informou duas criações e depois duas vistas sem alteração. O RVT foi fechado sem salvar e o manifesto foi restaurado. O DWG ausente na abertura foi copiado posteriormente. Naquela etapa, a resolução do DWG e a aparência visual ainda aguardavam conferência. A inspeção posterior está registrada acima.

Registros do IA Memory incluem a ocorrência da referência CAD, a lição e o teste manual planejado. Consulte [a validação](Visualizacao-3D.md#implementa%C3%A7%C3%A3o-local-vis-003).

## VIS-003 — Implementação inicial de V01 e V02

Implementados o planejamento, a configuração JSON, o adaptador Revit e o comando na faixa de opções. Vistas manuais são preservadas. Projetos com vínculos RVT são recusados até haver validação da visibilidade de coberturas vinculadas.

Na implementação inicial, a solução compilou em Release com zero erros e avisos e 41 testes portáteis passaram. A validação no Revit ainda estava pendente naquela entrega. O IA Memory recebeu os registros da etapa e da tentativa de teste com caminho inexistente.

## Consolidação do piloto e governança local

- VIS-001 / VIS-002 e RES-001 — Piloto com V01 axonométrica e V02 superior mobiliada no RVT de trabalho. A V02 foi conferida visualmente. O DWG e o template foram preservados. As medidas visuais adotadas são provisórias.
- Atualizados o estado, o roadmap e a orientação do piloto. Criados registros de sessão, acerto e observação no IA Memory.
- FND-007 — Definido o agente local de documentação. A descoberta pelo cliente ainda não foi validada.
- FND-009 / FND-010 — Git local vinculado ao repositório privado Engineering-BIM. Criadas dez labels específicas, três milestones e quatorze issues. Preparados modelos de issues e workflow. Os 26 testes portáteis passaram localmente em Release. Primeiro envio e execução no GitHub permanecem pendentes.
- IA Memory — Acrescentados registros da governança, do resultado dos testes e da limitação de leitura do RVT. A regressão correspondente permanece planejada.


[Estado atual](PROJECT-STATUS.md) · [Roadmap](ROADMAP.md) · [Visão geral](PROJECT-OVERVIEW.md)

Consolidação em 18/12/2026, organizada por etapa em ordem inversa. Os resultados abaixo pertencem às respectivas execuções. Os identificadores FND representam marcos do projeto.

## FND-006.C.4 — Atualização de continuidade

Atualizados PROJECT-STATUS.md, ROADMAP.md e CHANGELOG.md. A próxima decisão é autorizar uma validação interativa no Codex Desktop. O IA Memory exclusivo do Engineering-BIM e o agente de documentação entraram no planejamento. Nenhum deles foi criado nesta etapa.

### Casos iniciais para o IA Memory

| Erro não óbvio | Lição | Teste de regressão proposto e estado |
|---|---|---|
| FND-004.C — CS1705 ao compilar para .NET 8 | Conferir o runtime exigido pelas DLLs da build instalada antes de escolher o alvo pelo ano do Revit | Conferir System.Runtime das duas DLLs, comparar com o alvo e compilar o projeto experimental. A correção para .NET 10 já teve build bem-sucedido. Vinculação ao IA Memory pendente |
| FND-006.C.3 — Instruções disponíveis, leitura de documentos rejeitada | Validar separadamente descoberta e acesso aos arquivos. Uma sessão iniciada com sucesso pode falhar ao executar comandos | Repetir AGT-VAL-007 conforme o roadmap, registrar a modalidade de execução e conferir as quatro leituras. Teste no Desktop pendente. A causa no CLI continua em investigação |

## FND-006.C.3 — Diagnóstico aprovado, AGT-VAL-007 em aberto

O CLI não interativo rejeitou quatro comandos individuais de leitura antes de iniciar o PowerShell, com a mensagem `approval request failed`. A sessão principal conseguiu ler os quatro arquivos. Não houve concessão de confiança permanente nem desativação do sandbox. A validação no Desktop avaliará outra modalidade de uso e não comprovará uma correção do CLI.

## FND-006.C.2 — Descoberta automática aprovada

Na raiz do workspace, a primeira resposta da sessão efêmera do CLI identificou origem e conteúdo das instruções antes da primeira chamada de ferramenta. AGT-VAL-001 a 006 confirmados. A recuperação do estado ficou para C.3.

## FND-006.D — Continuidade aprovada

Criação de PROJECT-OVERVIEW.md, PROJECT-STATUS.md, ROADMAP.md e CHANGELOG.md. A documentação foi antecipada para preservar o contexto antes da validação independente. Naquele momento, a abertura da sessão ainda aguardava aprovação.

## FND-006.A a C.1 — Instruções

Planejamento e criação do [AGENTS.md](../AGENTS.md) com 16 seções. Integridade conferida no diagnóstico. O diretório da conversa de origem fica fora da hierarquia do workspace. A descoberta automática foi verificada posteriormente em FND-006.C.2.

Após a prova funcional, o usuário priorizou agentes, skills, governança, DevSecOps, trilha de aprendizagem e projeto residencial. WPF/MVVM e infraestrutura adicional passaram a depender de demanda.

## FND-005.B.3.C — Distribuição e primeira execução

- **C.4.B** — O botão Model Inspector abriu o TaskDialog no Projeto1 métrico. A consulta identificou projeto sem compartilhamento e build 26.5.10.38. O documento temporário foi fechado sem salvar.
- **C.4.A** — O Revit carregou o Host em contexto separado após autorização pontual. O journal registrou a criação do botão e a inicialização do pyRevit.
- **C.3** — Registro do manifesto por usuário apontando para as DLLs no D:. Os sete manifestos preexistentes permaneceram iguais na comparação feita naquela etapa.
- **C.1 e C.2** — Inventário, recompilação Release, 26 testes aprovados e cópia de nove artefatos com conferência SHA-256. A distribuição não incluiu DLLs Autodesk.

## FND-005.B.3.A e B — Model Inspector

O Adapter e o Host centralizaram as referências em [Revit.Build.props](../src/Revit.Build.props). A suíte chegou a 17 testes. A implementação do leitor, contrato, handler, composição, comando somente leitura, Ribbon e TaskDialog elevou o total para 26. A validação posterior em Revit cobriu o cenário de projeto vazio.

## FND-005.A a B.2 — Arquitetura e testes

A solução começou com Domain e Application. O gerenciamento centralizado, os lock files e três projetos de testes introduziram xUnit v3, Microsoft Testing Platform e ArchUnitNET. Na primeira execução, 11 testes passaram. As decisões foram registradas nos [ADRs 001–015](../governance/decisions/ADR-001-015.md) e nos [ADRs 016–025](../governance/decisions/ADR-016-025.md).

## FND-001 a 004 — Diagnóstico e correção de compatibilidade

O diagnóstico motivou o SDK local e a separação dos caches. O primeiro experimento com net8.0-windows falhou com CS1705. As DLLs do Revit 2026.5.1 exigiam System.Runtime 10. A revisão FND-004.C.1 adotou net10.0-windows, C# 14 e x64 na integração. Consultar a [matriz](Matriz-Compatibilidade.md) antes de comparar builds.

## VIS-004.C — Enquadramento PNG

A exportação do piloto revelou a V02 deslocada. Foi implementada a normalização do PNG com margem e inspeção dos pixels, sem alterar o modelo. A compilação Release e 86 testes passaram. A V02 histórica foi normalizada e conferida visualmente. A exportação completa pelo plugin no Revit permanece pendente de validação. O erro, a lição e a regressão estão registrados no IA Memory local.

## VIS-004.C — Validação no Revit e planejamento de níveis

A exportação completa foi validada na cópia descartável do piloto. O Revit foi fechado sem salvar e o registro temporário foi removido. Os hashes conferiram e a inspeção visual confirmou V01 e V02. A inspeção IFC independente permanece pendente. O planejamento passou a incluir níveis por pavimento, com cotas definidas por projeto.
