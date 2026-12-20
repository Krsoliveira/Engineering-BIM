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

VIS-001 foi aprovado na conversa. Em VIS-002, a cópia de trabalho RES-001-V01-V02.rvt recebeu V01 axonométrica com cobertura e V02 superior com cobertura oculta. A V02 foi conferida visualmente com mobiliário. O DWG aprovado indica 520 como 5,20 m. O avanço lateral simétrico e as dimensões de mobiliário são premissas visuais provisórias. O DWG e o template foram preservados. VIS-003 a VIS-006 ainda dependem de autorização e execução.

## Critérios de aceitação

- As vistas correspondem à revisão arquitetônica usada como origem. Confira escala, níveis, fases, aberturas e cobertura. Oculte elementos por vista quando essa for a intenção de apresentação.
- A segunda execução atualiza as vistas gerenciadas, preserva as vistas manuais e mantém a contagem prevista de vistas. Teste configuração, nomenclatura e regras que independem do Revit. Registre evidências da validação visual no aplicativo.
- A conferência de exportação e importação cobre escala, orientação, geometria, materiais e perdas. Identifique como ilustrativas as renderizações que incluírem propostas de acabamento.
- As vistas de coordenação apoiam a revisão. Dimensionamento, segurança e conformidade permanecem sujeitos à validação da profissional responsável.

Confirme as versões e consulte as referências oficiais antes de implementar. [Autodesk Revit](https://help.autodesk.com/), [Blender Python API](https://docs.blender.org/api/current/) e [IfcOpenShell](https://docs.ifcopenshell.org/).
