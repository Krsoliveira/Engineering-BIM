# Diretrizes de visualização 3D

O piloto é a ampliação residencial do Engineering-BIM. O vídeo “Pizzolato 1° projeto” orienta enquadramentos e navegação ao redor da residência, com atenção a fachadas, cobertura, escadas, ambientes mobiliados, garagem e paisagismo. As medidas vêm da documentação arquitetônica e do modelo aprovado.

Use as regras de escopo, aprovações, arquitetura, segurança, testes e coordenação do [AGENTS.md](../AGENTS.md). Reaproveite o workspace, os componentes e os agentes existentes. Proponha extensões quando o diagnóstico identificar uma necessidade concreta.

## Modelo de origem e ferramentas

- Priorize o RVT da revisão aprovada. Identifique arquivos RVT, SKP, DWG, IFC ou PDF disponíveis e confira revisão, cotas, níveis, cortes e fachadas. Use os arquivos SKP e DWG como referências importadas ou vinculadas. Reconstrua elementos BIM nativos apenas quando necessário e autorizado.
- Preserve coordenadas, unidades, níveis e vínculos. Distinga construção existente, demolição e ampliação com as fases ou a estratégia já adotada. Registre lacunas em dimensões, aberturas, materiais e soluções estruturais. Identifique acabamentos e decoração ainda indefinidos como propostas visuais.
- Mantenha o Revit como fonte oficial do modelo BIM. Use C# e a Revit API para automatizar vistas, câmeras, filtros e exportações. Limite eventual criação de elementos aos dados aprovados.
- Use IFC com IfcOpenShell ou Bonsai quando o intercâmbio exigir informações BIM. Avalie FBX ou outro formato suportado para geometria visual. Confira perdas de materiais e propriedades na transferência.
- Considere Blender e Python com `bpy` para visualização avançada. Dynamo pode servir à prototipagem e Twinmotion à apresentação rápida. Avalie Rhino, Unreal ou visualizador web quando houver demanda concreta.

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

VIS-001 foi aprovado na conversa. Em VIS-002, a cópia de trabalho RES-001-V01-V02.rvt recebeu V01 axonométrica com cobertura e V02 superior com cobertura oculta. A V02 foi conferida visualmente com mobiliário. O DWG aprovado indica 520 como 5,20 m. O avanço lateral simétrico e as dimensões de mobiliário são premissas visuais provisórias. O DWG e o template foram preservados. VIS-003 tem implementação local e validação funcional e visual no Revit. VIS-004 a VIS-006 seguem pendentes.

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

A V01 recebe orientação axonométrica fixa nos eixos do modelo e mantém a categoria de coberturas visível. A V02 recebe orientação superior e oculta essa categoria apenas na vista. O comando utiliza o mobiliário existente. Filtros, elementos ocultos individualmente e outras configurações podem influenciar a aparência. A API confirmou a orientação e a visibilidade da cobertura na cópia descartável. Na inspeção visual seguinte, a V01 mostrou a cobertura verde e a V02 mostrou o mobiliário sem cobertura, com o DWG carregado.

A validação funcional no Revit 2026.5 confirmou a criação com nomes alternativos, a preservação das vistas existentes, a repetição sem alterações e a atualização de estilo de uma vista gerenciada. O grupo do validador foi revertido e o comando real informou duas criações e depois duas vistas sem alteração. O RVT foi fechado sem salvar. A cópia abriu com uma referência CAD ausente. Na inspeção seguinte, uma nova cópia foi aberta com o DWG no caminho esperado e a API informou Loaded. As duas vistas foram examinadas na janela do Revit. A investigação identificou as duas entradas NotFound sem caminho como tabelas de notas-chave e de códigos de montagem. A cópia não apresentou etiquetas de nota-chave nem valores preenchidos nesses parâmetros. Não foi identificada necessidade de configurar essas tabelas para V01 e V02. Os relatórios de diagnóstico e inspeção visual permanecem no ambiente local, fora do repositório. A persistência após salvar e reabrir, a reversão por falha e projetos com vínculos RVT seguem pendentes de validação específica. O relatório funcional permanece no ambiente local. O comando não salva nem sincroniza o arquivo automaticamente. Consulte as referências da API para [orientação salva](https://help.autodesk.com/cloudhelp/2026/ENU/Revit-API-MainReference/files/html/ce6a54f4-9a7f-1131-6a67-fc65286feea4.htm) e [armazenamento extensível](https://help.autodesk.com/cloudhelp/2026/ENU/Revit-API-MainReference/files/html/79486a74-376c-9555-c873-45d5a750f051.htm).
