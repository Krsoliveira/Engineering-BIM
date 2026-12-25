# Diretrizes de visualização 3D

O piloto é a ampliação residencial do Engineering-BIM. O vídeo “Pizzolato 1° projeto” orienta enquadramentos e navegação ao redor da residência, com atenção a fachadas, cobertura, escadas, ambientes mobiliados, garagem e paisagismo. As medidas vêm da documentação arquitetônica e do modelo aprovado.

Use as regras de escopo, aprovações, arquitetura, segurança, testes e coordenação do [AGENTS.md](../AGENTS.md). Reaproveite o workspace, os componentes e os agentes existentes. Proponha extensões quando o diagnóstico identificar uma necessidade concreta.

## Validação IFC de 21/12/2026

O plugin passou a habilitar temporariamente propriedades comuns e quantitativos no template IFC da sessão. Os valores anteriores são restaurados e a transação é revertida. O piloto RES-001 R01 produziu 58 conjuntos de propriedades e 16 de quantitativos na V01, e 50 e 13 na V02. O teste de regressão confirmou os vínculos com paredes. A inspeção visual no BonsaiViewer confirmou a presença da cobertura na V01 e das paredes internas na V02. A comparação dimensional independente permanece pendente. O plugin foi registrado como padrão apenas no perfil local do Revit 2026.

## Modelo de origem e ferramentas

- Priorize o RVT da revisão aprovada. Identifique arquivos RVT, SKP, DWG, IFC ou PDF disponíveis e confira revisão, cotas, níveis, cortes e fachadas. Use os arquivos SKP e DWG como referências importadas ou vinculadas. Reconstrua elementos BIM nativos apenas quando necessário e autorizado.
- Preserve coordenadas, unidades, níveis e vínculos. Distinga construção existente, demolição e ampliação com as fases ou a estratégia já adotada. Registre lacunas em dimensões, aberturas, materiais e soluções estruturais. Identifique acabamentos e decoração ainda indefinidos como propostas visuais.
- Mantenha o Revit como fonte oficial do modelo BIM. Use C# e a Revit API para automatizar vistas, câmeras, filtros e exportações. Limite eventual criação de elementos aos dados aprovados.
- Use IFC com IfcOpenShell ou Bonsai quando o intercâmbio exigir informações BIM. Avalie FBX ou outro formato suportado para geometria visual. Confira perdas de materiais e propriedades na transferência.
- Considere Blender e Python com `bpy` para visualização avançada. Dynamo pode servir à prototipagem e Twinmotion à apresentação rápida. Avalie Rhino, Unreal ou visualizador web quando houver demanda concreta.

## Níveis dos projetos

Planejar os níveis a partir das cotas e referências verticais aprovadas para cada projeto. Níveis são referências horizontais para elementos associados e ajudam a organizar plantas, cortes e vistas 3D. A visibilidade em 3D depende da vista e de suas configurações.

| Exemplo de nome | Uso |
|---|---|
| Nível 1 – Térreo | Pavimento térreo, na cota definida pelo projeto |
| Nível 2 – Pavimento acima do térreo | Segundo nível de pavimento, quando existir |
| Fundação ou cobertura | Referência adicional quando necessária, com criação de planta avaliada separadamente |

A numeração é um exemplo. Confirme a nomenclatura, o significado de cada pavimento e a referência de elevação antes de criar níveis. A cota zero depende da referência adotada no projeto.

Na etapa de diagnóstico, inventariar níveis existentes, cotas, plantas associadas e elementos vinculados. Propor inclusões ou ajustes com base nos cortes e documentos aprovados. Mudanças em níveis existentes podem afetar elementos condicionados a eles e as vistas associadas. Solicitar aprovação antes de editar o RVT.

Na validação futura, conferir cortes e elevações e, quando aplicável, ajustar as caixas de corte das vistas 3D às cotas aprovadas. Verificar os elementos visíveis e os vínculos de nível. Preservar coordenadas e níveis existentes até a revisão autorizada.

Referências da Autodesk [níveis](https://help.autodesk.com/cloudhelp/2026/ENU/Revit-Model/files/GUID-10A920FD-1A4C-457B-8827-D36AD7EA2D23.htm), [criação de níveis](https://help.autodesk.com/cloudhelp/2026/ENU/Revit-Model/files/GUID-54EDD889-9AEA-40B5-BD60-FC2F860DF95D.htm), [níveis em vistas 3D](https://help.autodesk.com/cloudhelp/2026/ENU/Revit-DocumentPresent/files/GUID-6D4BDA86-0A13-4C2B-B5F3-E4999A729699.htm) e [caixas de corte](https://help.autodesk.com/cloudhelp/2026/ENU/Revit-DocumentPresent/files/GUID-BC219BE7-2917-47A8-9596-71C6C01659CF.htm).

## Catálogo de vistas

| ID | Vista ou entrega |
|---|---|
| V01 | Axonométrica geral com cobertura e volumetria completa |
| V02 | Vista superior 3D mobiliada com cobertura ocultada apenas nessa vista |
| V03 | Fachada frontal e perspectivas externas com garagem e paisagismo |
| V04 | Interiores prioritários, incluindo sala e cozinha, com mobiliário e acabamentos |
| V05 | Cortes 3D por pavimento, com caixa de corte e visibilidade controlada |
| V06 | Comparativo entre existente e ampliação, com fases e legenda |
| V07 | Vistas de estrutura, elétrica e hidrossanitário, além de uma vista integrada de coordenação, conforme a disponibilidade dos modelos |
| V08 | Renderizações diurnas e noturnas e vídeo opcional de passeio ou órbita |

## Etapas propostas

| Etapa | Entrega |
|---|---|
| VIS-001 | Diagnóstico somente leitura. Inventariar ferramentas, versões, arquivos, agentes e automações. Mapear a cobertura de V01 a V08 e propor o menor escopo para VIS-002, com dependências, riscos, estimativa, arquivos afetados e critérios de aceitação. |
| VIS-002 | Em cópia autorizada, produzir uma axonométrica e uma vista superior mobiliada. Verificar as operações `View3D.CreateIsometric` e `View3D.CreatePerspective` na API da versão instalada. Ajustar orientação, caixa de corte, templates, filtros, categorias, fases e nível de detalhe conforme a vista. Validar o resultado no Revit. |
| VIS-003 | Automatizar a criação e atualização das vistas na solução existente. Usar nomes estáveis, configuração externa validada e identificação explícita das vistas gerenciadas. Preservar vistas manuais e tratar modelos vinculados e documentos somente leitura. |
| VIS-004 | Exportar PNG em resolução configurável, com 1920 × 1080 como referência para apresentação. Testar um formato de intercâmbio. Registrar revisão, escala, unidades, orientação e perdas. Manter alterações decorativas externas fora do RVT até eventual aprovação. |
| VIS-005 | Opcional. Usar script Python reproduzível para importar a geometria validada, organizar coleções, mapear materiais PBR, configurar luz e câmeras e renderizar com Cycles ou Eevee conforme versão e hardware. Usar recursos licenciados e preservar a geometria técnica. Gerar `.blend`, imagens e MP4 quando aprovado. Registrar parâmetros e versões. |
| VIS-006 | Entregar catálogo, imagens, código e scripts, configurações, evidências de validação e instruções de reprodução nos diretórios do projeto. Comparar o resultado com a referência visual e apresentar limitações antes de solicitar integração ao fluxo principal. |

VIS-001 foi aprovado na conversa. Em VIS-002, a cópia de trabalho RES-001-V01-V02.rvt recebeu V01 axonométrica com cobertura e V02 superior com cobertura oculta. A V02 foi conferida visualmente com mobiliário. O DWG aprovado indica 520 como 5,20 m. O avanço lateral simétrico e as dimensões de mobiliário são premissas visuais provisórias. O DWG e o template foram preservados. VIS-003 foi integrada ao repositório com validação funcional e visual no Revit. A implementação VIS-004.B foi validada no Revit e integrada à main pelo PR 18.

## Critérios de aceitação

- As vistas correspondem à revisão arquitetônica usada como origem. Confira escala, níveis, fases, aberturas e cobertura. Oculte elementos por vista quando essa for a intenção de apresentação.
- A segunda execução atualiza as vistas gerenciadas, preserva as vistas manuais e mantém a contagem prevista de vistas. Teste configuração, nomenclatura e regras que independem do Revit. Registre evidências da validação visual no aplicativo.
- A conferência de exportação e importação cobre escala, orientação, geometria, materiais e perdas. Identifique como ilustrativas as renderizações que incluírem propostas de acabamento.
- As vistas de coordenação apoiam a revisão. Dimensionamento, segurança e conformidade permanecem sujeitos à validação da profissional responsável.

Confirme as versões e consulte as referências oficiais antes de implementar. [Autodesk Revit](https://help.autodesk.com/), [Blender Python API](https://docs.blender.org/api/current/) e [IfcOpenShell](https://docs.ifcopenshell.org/).

## Implementação local VIS-003

O comando **Engineering BIM > Visualização > Vistas V01 / V02** está implementado no código do Host. A configuração `src/EngineeringBim.Revit.Host/Configuration/visualization-views.json` define os nomes e é copiada para a saída da compilação. Mantenha o JSON ao lado da DLL do Host.

O comando consulta o documento ativo, apresenta uma confirmação e cria ou atualiza as vistas em uma transação. A identificação usa metadados próprios nas vistas criadas. Vistas manuais com nomes iguais são preservadas. O comando usa o nome configurado quando disponível. Em caso de conflito, acrescenta ` (Engineering BIM)` e, se necessário, um número a partir de 2. O nome alternativo de uma vista gerenciada é mantido nas execuções seguintes, mesmo se o nome original ficar disponível. Vistas gerenciadas bloqueadas, com template ou caixa de corte ativa exigem revisão. O comando recusa documentos somente leitura e projetos com vínculos RVT, cuja visibilidade de cobertura exige avaliação específica.

As duas vistas gerenciadas usam o estilo gráfico Sombreado com arestas (`DisplayStyle.ShadingWithEdges`). A aparência final também depende dos materiais, filtros e demais configurações do modelo. Consulte a [propriedade DisplayStyle](https://help.autodesk.com/view/RVT/2026/ENU/?guid=cb080c50-c86f-80e9-7706-d5998d122b3a) e a [enumeração DisplayStyle](https://help.autodesk.com/view/RVT/2026/ENU/?guid=c12fdb48-6127-0e0e-0fdc-9f370beb74ca) da API do Revit.

A V01 recebe orientação axonométrica fixa nos eixos do modelo e mantém a categoria de coberturas visível. A V02 recebe orientação superior e oculta essa categoria apenas na vista. As duas ocultam os níveis, cujas linhas se estendem além da casa e reduziriam o modelo na imagem exportada. O comando utiliza o mobiliário existente. Filtros, elementos ocultos individualmente e outras configurações podem influenciar a aparência. A API confirmou a orientação e a visibilidade da cobertura na cópia descartável. Na inspeção visual seguinte, a V01 mostrou a cobertura verde e a V02 mostrou o mobiliário sem cobertura, com o DWG carregado.

A validação funcional no Revit 2026.5 confirmou a criação com nomes alternativos, a preservação das vistas existentes, a repetição sem alterações e a atualização de estilo de uma vista gerenciada. O grupo do validador foi revertido e o comando real informou duas criações e depois duas vistas sem alteração. O RVT foi fechado sem salvar. A cópia abriu com uma referência CAD ausente. Na inspeção seguinte, uma nova cópia foi aberta com o DWG no caminho esperado e a API informou Loaded. As duas vistas foram examinadas na janela do Revit. A investigação identificou as duas entradas NotFound sem caminho como tabelas de notas-chave e de códigos de montagem. A cópia não apresentou etiquetas de nota-chave nem valores preenchidos nesses parâmetros. Não foi identificada necessidade de configurar essas tabelas para V01 e V02. Os relatórios de diagnóstico e inspeção visual permanecem no ambiente local, fora do repositório. A persistência após salvar e reabrir, a reversão por falha e projetos com vínculos RVT seguem pendentes de validação específica. O relatório funcional permanece no ambiente local. O comando não salva nem sincroniza o arquivo automaticamente. Consulte as referências da API para [orientação salva](https://help.autodesk.com/cloudhelp/2026/ENU/Revit-API-MainReference/files/html/ce6a54f4-9a7f-1131-6a67-fc65286feea4.htm) e [armazenamento extensível](https://help.autodesk.com/cloudhelp/2026/ENU/Revit-API-MainReference/files/html/79486a74-376c-9555-c873-45d5a750f051.htm).

## VIS-004.B — Exportação preparada

O comando **Engineering BIM > Visualização > Exportar V01 / V02** prepara a exportação das vistas 3D gerenciadas. As vistas precisam existir no documento ativo e ter orientação salva. O comando recusa vistas ausentes, duplicadas ou em perspectiva. A exportação IFC recusa projetos com vínculos RVT enquanto esse cenário não for validado.

A configuração `src/EngineeringBim.Revit.Host/Configuration/visualization-exports.json` define a largura solicitada e os formatos. Os valores aceitos em `formats` são `PNG` e `IFC4RV`. A largura pode ficar entre 256 e 8192 pixels. O padrão é 1920. A altura acompanha a proporção produzida pelo Revit.

Informe o código do projeto e a revisão. Selecione uma pasta existente e confira a confirmação. O comando cria uma subpasta exclusiva para a execução e não sobrescreve arquivos anteriores. Uma falha pode deixar arquivos parciais na subpasta indicada na mensagem.

Para cada vista, o comando solicita PNG e/ou IFC4 Reference View conforme a configuração. Os nomes incluem projeto, revisão e identificador da vista. O manifesto registra orientação, escala da vista, unidades de exibição, dimensões reais das imagens e hashes. O relatório resume os arquivos e as limitações.

O PNG não garante escala métrica. O IFC usa o filtro da vista e uma transação temporária revertida. A câmera e os materiais podem sofrer perdas. O comando não salva nem sincroniza o RVT. A exportação do piloto foi verificada em VIS-004.C. A normalização do PNG foi validada pelo plugin no Revit.

O IFC leva a fase de criação e a de demolição de cada parede. Elementos demolidos, temporários ou futuros na fase da vista ficam fora do arquivo; a confirmação e o relatório informam quantas paredes, coberturas e pisos são. Outras categorias, como mobiliário, portas e janelas, também podem ficar fora, sem mensagem. Se a fase de alguma parede não conferir com o modelo, a exportação termina com erro. Regras no [ADR-029](../governance/decisions/ADR-029.md).

### Conferência no piloto

Abra uma cópia descartável autorizada e confirme a existência das vistas gerenciadas. Se estiverem ausentes, a criação pela VIS-003 exige autorização no contexto da cópia. Confirme a revisão e escolha uma pasta exclusiva para a saída.

Confira as imagens quanto ao enquadramento, à cobertura e ao mobiliário. Abra os IFCs em um visualizador autorizado e compare elementos, unidades, coordenadas e uma medida de referência identificada no modelo. A cota 520 do DWG aprovado corresponde a 5,20 m. Confirme os mesmos pontos no modelo antes de usar essa medida na comparação.

Registre diferenças de geometria, materiais e propriedades. A reversão do IFC foi executada no piloto. A inspeção visual das cópias IFC foi realizada no BonsaiViewer.

A implementação utiliza [ImageExportOptions](https://help.autodesk.com/cloudhelp/2026/ENU/Revit-API-MainReference/files/html/c2e823a1-6eb0-2bf3-f07b-ed46d8f7b70a.htm), [IFCExportOptions.FilterViewId](https://help.autodesk.com/cloudhelp/2026/ENU/Revit-API-MainReference/files/html/927884ac-60b2-fe93-faac-8212d26ebd6a.htm) e [Document.Export para IFC](https://help.autodesk.com/cloudhelp/2026/ENU/Revit-API-MainReference/files/html/7efa4eb3-8d94-b8e7-f608-3dbae751331d.htm).

## VIS-004.C — Enquadramento PNG validado no piloto

A exportação inicial R01 no Revit 2026.5 gerou os quatro arquivos. O PNG V02 ficou deslocado para o canto superior esquerdo. A causa específica do deslocamento permanece em investigação.

A exportação PNG inspeciona os pixels e normaliza imagens deslocadas quando o fundo é uniforme. O conteúdo é centralizado com margem, preservando a proporção e as dimensões do arquivo. Imagens vazias são recusadas e fundos não uniformes exigem conferência visual. A normalização não recupera conteúdo já cortado na origem.

Imagens em que o conteúdo ocupa menos da metade nas duas direções também são recortadas e ampliadas, com perda de nitidez. Em vistas sem fundo próprio, a cor de fundo vem das Opções do Revit; nas demais, dos cantos da imagem. Se os níveis ainda estiverem visíveis, o relatório pede para executar Vistas V01 / V02 antes de exportar. Eixos, planos de referência e arquivos CAD distantes também podem aumentar a área da imagem e não foram testados.

A compilação Release e 86 testes locais passaram. Em 21/12/2026, a exportação completa pelo plugin no Revit 2026.5 foi executada em uma cópia descartável. A V01 exibiu cobertura e a V02 apresentou a planta centralizada com mobiliário e cobertura oculta. Os quatro arquivos corresponderam aos hashes e tamanhos do manifesto.

A inspeção textual dos IFCs confirmou IFC4, comprimentos em milímetros, perfil de referência de 5200 mm, seis paredes e sete móveis em cada arquivo. A cobertura consta apenas na V01. No BonsaiViewer, a V01 exibiu a cobertura e a V02 exibiu as paredes internas com a cobertura oculta. A seleção de uma parede em cada cópia mostrou atributos e propriedades IFC. As cópias mantiveram seus hashes SHA-256. A inspeção não incluiu medição dimensional independente. O Revit foi fechado sem salvar o RVT e o registro temporário foi removido.

O relatório local está em `sandbox/VIS-004-validacao-20261221T105354Z-4793f4fc/validacao-final.md`, relativo a `D:\Engineering-BIM`. O IA Memory mantém EBIM-ERR-0005, EBIM-LES-0005 e EBIM-REG-0005.


## Correção de quantitativos de partes da cobertura — candidato local

Em 24/12/2026, a exportação IFC passou a reconhecer a assinatura de dupla conversão de área em partes extrudadas de cobertura. O fluxo confere unidades SI, perfil poligonal fechado, ausência de aberturas e correspondência geométrica antes de corrigir NetArea, NetVolume e GrossVolume. Não usa medidas ou IDs fixos do piloto. Não é uma validação geral de todos os quantitativos IFC.

O IFC bruto é preservado como `*.autodesk-original.ifc`; o IFC de entrega usa o nome normal. Cada vista recebe `*.roof-quantities.json`, com hashes antes/depois e os valores alterados. O manifesto inclui esses relatórios. A V02 sem cobertura recebe relatório com zero alterações. Não somar os quantitativos do IfcRoof com suas partes.

O candidato foi validado no Revit e em 138 testes portáteis, com geometria/GUIDs e RVT original preservados. A instalação padrão ainda aponta para a versão anterior após restauração do manifesto. Revisão, publicação e instalação permanente dependem de autorização. Consulte [EBIM-OBS-0011](../memory/observations/EBIM-OBS-0011.md) e a issue #9.


### Instalação padrão validada em 24/12/2026

A pendência de publicação e instalação do candidato descrita acima foi resolvida pelo PR #41 (commit de código 92b8ad4). O manifesto padrão aponta para artifacts/releases/revit/vis-004-roof-92b8ad4/EngineeringBim. Nova sessão confirmou DLLs e versão informativa; a exportação instalada de V01/V02 passou na auditoria geométrica, de quantitativos e de preservação. Original preservado e cópia fechada sem salvar. CI/SBOM passaram; 139 testes locais aprovados. A correção mantém os limites de geometria descritos nesta seção. Evidências no [IA Memory](../memory/observations/EBIM-OBS-0011.md).

## Volume das paredes no IFC

No piloto RES-001, `GrossVolume` e `GrossSideArea` das paredes já descontam os vãos que chegam ao piso, mas não os vãos com peitoril. Os valores vêm assim do exportador da Autodesk; o plugin não os altera.

- Para volume líquido, usar `NetVolume`, depois de compará-lo com a geometria do arquivo.
- Não usar `GrossVolume` nem `GrossSideArea` como parede sem desconto de vãos.
- Não subtrair os vãos do bruto, porque os vãos até o piso seriam descontados duas vezes.
- O critério padrão é a área líquida, com desconto de todos os vãos, conforme o [ADR-028](../governance/decisions/ADR-028.md).
- Se o contrato pedir a parede cheia, somar os vãos ao líquido.

A amostra tem cinco paredes com vão, em um único projeto. Repetir a conferência em cada obra. Medidas e limites em [EBIM-OBS-0014](../memory/observations/EBIM-OBS-0014.md).
