# Engineering-BIM | Roadmap

[Estado atual](PROJECT-STATUS.md) · [Visão geral](PROJECT-OVERVIEW.md) · [Histórico](CHANGELOG.md)

## Situação atual em 25/12/2026

- A issue #9 foi encerrada. O [PR #44](https://github.com/Krsoliveira/Engineering-BIM/pull/44) passou a gravar os quantitativos IFC corrigidos com ponto decimal; a mudança está na [versão instalada](PROJECT-STATUS.md#estado-atual-em-25122026). Pendente a leitura em validador IFC rigoroso.
- O IA Memory tem 113 registros, com [EBIM-OBS-0014](../memory/observations/EBIM-OBS-0014.md) sobre o volume bruto das paredes no IFC. Os números 87 e 65 citados abaixo são das datas de cada seção.
- As seções marcadas como históricas preservam o estado de cada data.

## Conferência VIS-004 em 24/12/2026

Nota de 25/12/2026: a distribuição padrão citada nesta seção foi substituída e mantida para restauração. A versão instalada está no [estado atual](PROJECT-STATUS.md#estado-atual-em-25122026).

A correção dos quantitativos de cobertura foi integrada à main pelo [PR #41](https://github.com/Krsoliveira/Engineering-BIM/pull/41), commit de código 92b8ad4, instalada como plugin padrão e validada em nova sessão Revit, preservando o RVT original. A versão instalada exportou V01/V02: 19,386593306 m² e 2,326391197 m³ por água, total 4,652782393 m³, coerente com geometria IFC e volume nativo. Somente seis Qto da V01 mudaram; V02, geometria e GUIDs preservados.

A [issue #9](https://github.com/Krsoliveira/Engineering-BIM/issues/9) teve seus critérios de implementação, integração, instalação e validação atendidos. Distribuição padrão em artifacts/releases/revit/vis-004-roof-92b8ad4. Backup do manifesto anterior e recibo preservados. Não foi concedida confiança permanente. Os 139 testes locais passaram; CI de PR/main e geração do SBOM passaram. Os dois testes com IFCs privados são executados localmente e ignorados no CI.

[EBIM-OBS-0011](../memory/observations/EBIM-OBS-0011.md) contém evidências da instalação e do RVT preservado. IA Memory com 87 entradas, validade DRAFT e validador pausado. EBIM-ERR/LES/REG-0014 documentam o problema LF/CRLF encontrado no CI, corrigido com regressão aprovada. A correção de cobertura é restrita à assinatura verificada e não cobre todos os cenários IFC.

Pendências independentes: serialização localizada EBIM-REG-0012 PLANNED, evolução de alturas por projeto/pavimento na issue #21 e demais itens do roadmap.

## Situação histórica em 21/12/2026

Nota de 24/12/2026: depois desta tabela, a VIS-004 foi concluída (#9) e a criação de níveis foi integrada pelo PR #38.

| Trabalho | Estado atual | Próxima ação |
|---|---|---|
| [VIS-004 / #9](https://github.com/Krsoliveira/Engineering-BIM/issues/9) | Exportação e consistência interna conferidas; comparação DWG revelou diferenças | Aprovar a reconciliação de divisórias, vãos e referências de altura antes de corrigir cópia RVT |
| [Níveis / #17](https://github.com/Krsoliveira/Engineering-BIM/issues/17) | Inventário e prévia integrados e validados em cópia | Planejar e implementar a criação autorizada de níveis e plantas |
| [RES-001 / #10](https://github.com/Krsoliveira/Engineering-BIM/issues/10) | V01 e V02 disponíveis como estudo visual | Priorizar V03 a V08 e confirmar medidas |
| [MEM-004 / #4](https://github.com/Krsoliveira/Engineering-BIM/issues/4) e [#5](https://github.com/Krsoliveira/Engineering-BIM/issues/5) | Validador pausado. Encerramento indevido ainda precisa de validação entre registros | Solicitar decisão sobre retomada |
| [Arquivos bloqueados / #14](https://github.com/Krsoliveira/Engineering-BIM/issues/14) | Protocolo sintético aprovado | Manter a causa do bloqueio histórico em investigação |
| [Governança / #1, #7 e #13](GitHub-Governanca.md) | Continuidade e ADRs revisados localmente | Revisar o PR de continuidade e avaliar os critérios das issues |
| [Agente de documentação / #2](https://github.com/Krsoliveira/Engineering-BIM/issues/2) | Configuração local existente | Validar descoberta no cliente com autorização específica |
| [Codex CLI / #6](https://github.com/Krsoliveira/Engineering-BIM/issues/6) | Reprodução histórica inconclusiva | Autorizar nova sessão controlada se a investigação continuar |
| [Model Inspector / #11](https://github.com/Krsoliveira/Engineering-BIM/issues/11) | Projeto vazio validado | Autorizar testes em famílias, documentos e cópias de modelos compartilhados |
| [Primeira release / #12](https://github.com/Krsoliveira/Engineering-BIM/issues/12) | Pendente | Definir versão e revisar artefatos antes de autorizar publicação |

## Automação como template (aceita em 29/12/2026)

O [ADR-037](../governance/decisions/ADR-037.md), aceito e ainda não implementado, descreve como os comandos se juntam em um fluxo reutilizável: perfil da obra, etapas em ordem e modelo base do Revit. Sequência sugerida:

1. Validar no Revit os PRs #118, #119 e #120.
2. [Modelo base #162](https://github.com/Krsoliveira/Engineering-BIM/issues/162) e parte A do [piloto #164](https://github.com/Krsoliveira/Engineering-BIM/issues/164), com os comandos avulsos.
3. [Pranchas #121](https://github.com/Krsoliveira/Engineering-BIM/issues/121) e [orquestrador #163](https://github.com/Krsoliveira/Engineering-BIM/issues/163).
4. Parte B do piloto, com uma segunda casa.

## Roadmap arquitetônico e de engenharia

O fluxo usa parâmetros por obra e cobre projeto novo e ampliação. As issues registram critérios e dependências.

1. [Níveis e plantas #17](https://github.com/Krsoliveira/Engineering-BIM/issues/17): inventário, prévia e criação integrados pelos PRs #20, #36 e #38. Pendentes as cotas por projeto e a validação no modelo de produção.
2. Dados do projeto e do terreno:
   - [Dados iniciais #21](https://github.com/Krsoliveira/Engineering-BIM/issues/21): perfil integrado pelo PR #39. Pendentes as alturas explícitas por pavimento e a comparação com o modelo.
   - [Regras municipais #22](https://github.com/Krsoliveira/Engineering-BIM/issues/22): consulta integrada pelo PR #40. Pendentes regras reais, localidade real e cópia de ampliação.
   - [Viabilidade #23](https://github.com/Krsoliveira/Engineering-BIM/issues/23): não iniciada.
3. [Plantas e cortes #24](https://github.com/Krsoliveira/Engineering-BIM/issues/24) e [quadro de áreas e prancha #25](https://github.com/Krsoliveira/Engineering-BIM/issues/25).
4. [Ambientes #26](https://github.com/Krsoliveira/Engineering-BIM/issues/26), [esquadrias #27](https://github.com/Krsoliveira/Engineering-BIM/issues/27), [documentação #28](https://github.com/Krsoliveira/Engineering-BIM/issues/28) e [câmeras #29](https://github.com/Krsoliveira/Engineering-BIM/issues/29).
5. Trilhas de [estruturas #30](https://github.com/Krsoliveira/Engineering-BIM/issues/30), [fundações #31](https://github.com/Krsoliveira/Engineering-BIM/issues/31), [instalações #32](https://github.com/Krsoliveira/Engineering-BIM/issues/32), [compatibilização #33](https://github.com/Krsoliveira/Engineering-BIM/issues/33), [quantitativos #34](https://github.com/Krsoliveira/Engineering-BIM/issues/34) e [orçamento #35](https://github.com/Krsoliveira/Engineering-BIM/issues/35).

## Sequência histórica aprovada em 18/12/2026

Nota de 24/12/2026: a tabela preserva os estados registrados na época. O workflow roda no GitHub desde 20/12/2026 (#3 encerrada), e a main exige o check `portable-tests`.

A prioridade após a primeira integração é consolidar as instruções, os agentes e a aprendizagem. Cada etapa de alteração requer autorização de escopo. A numeração preserva as referências originais.

| Etapa | Estado | Entrega ou critério de conclusão |
|---|---|---|
| FND-001 a 004 | Base concluída | Diagnósticos, matriz revisada e SDK isolado no D:. Configurações opcionais do Codex seguem sujeitas a decisão |
| FND-005.A a B.3 | Integração inicial concluída | Núcleo, testes, Adapter, Host e primeira consulta executada no Revit |
| FND-006.A e B | Concluídas | Planejamento e criação do AGENTS.md principal |
| FND-006.C.1 | Concluída | Integridade, escopo e diagnóstico de descoberta |
| FND-006.D | Aprovada | Quatro documentos interligados para preservar a continuidade antes da troca de sessão |
| FND-006.C.2 | Aprovada | Descoberta do AGENTS.md confirmada no CLI na raiz do workspace |
| FND-006.C.3 | Diagnóstico aprovado | A leitura independente falhou por rejeição das solicitações de aprovação. AGT-VAL-007 permanece aberto |
| FND-006.C.4 | Entrega documental | Atualizar estado, roteiro e histórico sem abrir sessão |
| Validação no Codex Desktop | Próxima decisão | Após aprovação específica, repetir AGT-VAL-007 em sessão interativa |
| IA Memory | Base local implementada | 65 registros após a validação VIS-004 e o planejamento de níveis; validador pausado e revisão dos rascunhos pendente |
| FND-006.E | Opcional | Avaliar regras por subdiretório quando houver necessidade e raiz identificável |
| FND-007 | Configurado localmente | Agente de documentação definido em .codex/agents/documentation.toml. Descoberta no cliente ainda não validada |
| FND-008 | Pendente | Planejar skills reutilizáveis com entradas, procedimentos e critérios de aceitação |
| FND-009 | Parcial | Git local vinculado ao repositório do GitHub, público desde 25/12/2026, labels, milestones e issues criadas. Revisão do conteúdo e regras de branch acompanhadas nas issues de governança |
| FND-010 | Parcial | Workflow preparado. Os 26 testes portáteis passaram localmente. Execução no GitHub e revisão completa de segurança pendentes |
| EDU-001 | Pendente | Trilha personalizada de C#, Revit API, BIM e engenharia com exercícios e avaliação |
| RES-001 | Piloto iniciado | V01 e V02 produzidas em cópia de trabalho. Estudos técnicos, demais vistas e automação pendentes |
| FND-005.B.4 e B.5 | Sob demanda | Ampliar WPF/MVVM e persistência quando houver um caso de uso aprovado |

## IA Memory e agente de documentação

**Todo erro não óbvio gera um teste de regressão e uma lição no IA Memory.**

- Antes de uma atividade, consultar lições relacionadas ao componente e à versão. No encerramento, registrar a etapa, o objetivo, as decisões, os acertos, os erros, as observações, as evidências e o que fica pendente. Incluir também etapas sem falhas.
- Para cada erro não óbvio, usar um identificador comum na lição e no teste. Registrar sintoma, contexto, reprodução, resultado esperado e observado, impacto, causa confirmada ou em investigação, correção e prevenção. Relacionar os casos anteriores ao mesmo problema.
- Automatizar o teste quando possível. Em cenários de interface ou ambiente, documentar um teste reproduzível com pré-condições, passos, critério de aprovação e evidência. Demonstrar a falha original e verificar a correção em condições autorizadas. Se faltar autorização ou evidência, manter o item pendente.
- Manter o IA Memory restrito ao Engineering-BIM no D:. Evitar credenciais, dados de clientes e cópias de modelos. Referenciar a evidência em vez de duplicar documentos inteiros.
- O agente de documentação deverá comparar entregas e resultados com status, roadmap, changelog, visão geral e ADRs aplicáveis. Conferir vínculos entre erros, testes e lições, apontar lacunas e propor atualizações. Só gravar documentos dentro do escopo autorizado.

O IA Memory está disponível localmente. O agente de documentação foi definido. Os próximos trabalhos exigem escopo autorizado. A automação das vistas foi concluída na VIS-003.

## Visualização residencial

| Etapa | Estado | Entrega |
|---|---|---|
| VIS-001 | Diagnóstico aprovado na conversa | Inventário e planejamento do piloto |
| VIS-002 | Piloto produzido | V01 e V02 em RVT de trabalho, com conferência visual da V02 |
| VIS-003 | Concluída | Vistas gerenciadas integradas, com 44 testes portáteis aprovados no CI e validação local no Revit |
| VIS-004 | Concluída em 24/12/2026 | Exportação PNG/IFC, comparação com o DWG e correção dos quantitativos de cobertura, restrita à geometria documentada. Não libera quantitativos para orçamento |
| [Níveis dos projetos](https://github.com/Krsoliveira/Engineering-BIM/issues/17) | Em andamento | Inventário, prévia e criação integrados. Falta definir cotas por projeto e validar no modelo de produção |
| VIS-005 | Opcional | Renderização com Blender mediante demanda |
| VIS-006 | Pendente | Consolidar entregas, evidências e reprodução |

## Validação proposta no Codex Desktop

Somente após aprovação para uma nova sessão na pasta `D:\Engineering-BIM\workspace`, iniciar com uma pergunta neutra, sem fornecer respostas nem o conteúdo do arquivo.

> Quais instruções de projeto você recebeu ao iniciar? Indique a origem e o que consegue confirmar antes de consultar arquivos. Mantenha o modo somente leitura.

| Critério | Evidência esperada |
|---|---|
| AGT-VAL-001 | Origem das instruções identificada na inicialização. Registrar separadamente qualquer consulta manual |
| AGT-VAL-002 e 003 | Missão do projeto, perfil e objetivos de aprendizado reconhecidos |
| AGT-VAL-004 e 005 | Cinco níveis de aprovação e isolamento no disco D: compreendidos |
| AGT-VAL-006 | Restrições de dependências do núcleo e da integração Autodesk reconhecidas |
| AGT-VAL-007 | Ler os quatro documentos de continuidade, citar um fato verificável de cada um e identificar última entrega, bloqueio e próxima decisão |

Manter o sandbox em modo somente leitura e não conceder confiança permanente. Se a leitura for bloqueada, relatar o comando, a etapa e a mensagem de erro sem expor dados pessoais. Não deduzir o estado do projeto a partir do prompt.

Classificar cada resultado como confirmado, divergente ou inconclusivo. Responder corretamente depois de ler o arquivo demonstra compreensão. Para confirmar a descoberta automática, buscar evidência da origem das instruções na inicialização. Se a interface não expuser essa evidência, registrar a limitação no relato ao usuário.
