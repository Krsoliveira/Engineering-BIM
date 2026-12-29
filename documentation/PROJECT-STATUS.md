# Engineering-BIM | Estado e retomada

## Estado atual em 25/12/2026

- **Plugin:** onze comandos na main. Model Inspector, inventário, prévia e criação de níveis e plantas, perfil do projeto, regras municipais, vistas V01/V02, exportação PNG/IFC, levantamento de paredes, prévia e criação de paredes e pisos por medidas.
- **Instalado no Revit 2026:** distribuição `icones-1115a70`, gerada da main e instalada como padrão em 25/12/2026. Acrescenta ícones aos onze botões, nos temas claro e escuro. Mantém os pisos pelo contorno das paredes, conforme o [ADR-032](../governance/decisions/ADR-032.md), no botão Criar paredes e pisos, a planilha de medidas do [ADR-031](../governance/decisions/ADR-031.md), a prévia com a planta e a criação de paredes do [ADR-030](../governance/decisions/ADR-030.md), o enquadramento das imagens V01 e V02, o aviso de coberturas e pisos fora do IFC pela fase, a fase das paredes no IFC e no levantamento, conforme o [ADR-029](../governance/decisions/ADR-029.md), o levantamento do [ADR-028](../governance/decisions/ADR-028.md) e as regras de escrita do [ADR-027](../governance/decisions/ADR-026-027.md). A instalação foi conferida em cópia de um projeto de teste de 42 m² com os ícones no tema escuro, o Model Inspector, o Inventário de níveis e a prévia de paredes e pisos por um arquivo JSON. Os demais comandos foram validados com pacotes anteriores e não foram repetidos neste. Os limites estão nos ADRs. A distribuição anterior, `pisos-a2c086b`, foi mantida para restauração.
- **Quantitativos IFC:** a gravação com ponto decimal ([PR #44](https://github.com/Krsoliveira/Engineering-BIM/pull/44)) continua na versão instalada. O piloto não tem valor inteiro nos quantitativos corrigidos; esse caso está coberto só pelos testes automatizados.
- **Testes:** 493 aprovados localmente em 25/12/2026, no commit `1115a70`, nenhum ignorado. O CI da main passou no mesmo commit; nele, os três testes com IFC privado são ignorados.
- **IA Memory:** 113 registros, validade DRAFT e validador pausado. O [PR #46](https://github.com/Krsoliveira/Engineering-BIM/pull/46) integrou 22 registros da VIS-003 que só existiam em uma cópia local.
- **Issues encerradas:** #3, #8, #9, #43, #45, #47, #49, #51, #53, #55, #57, #59, #61, #65, #67, #69, #71, #75, #77, #79, #81, #83, #85, #89, #91, #96, #105, #112 e #114. As issues #17, #21 e #22 têm entregas integradas e seguem abertas pelos critérios restantes.

## Próximas decisões

- Validar no Revit o comando [Vistas por pavimento](Vistas-por-Pavimento.md) ([#24](https://github.com/Krsoliveira/Engineering-BIM/issues/24)) e decidir sobre o [ADR-036](../governance/decisions/ADR-036.md). O comando não está na versão instalada.
- Conferir a gravação de valor inteiro (`6.`) em um leitor IFC rigoroso, com amostra fictícia.
- Definir as cotas da próxima obra ([#17](https://github.com/Krsoliveira/Engineering-BIM/issues/17)) e as alturas explícitas por pavimento ([#21](https://github.com/Krsoliveira/Engineering-BIM/issues/21)). Alterações no RVT exigem autorização específica.
- Decidir se o aviso de elementos fora do IFC pela fase deve cobrir também mobiliário, portas, janelas e outras categorias. Hoje conta paredes, coberturas e pisos ([ADR-029](../governance/decisions/ADR-029.md)).
- Comparar o [levantamento de paredes](Levantamento-Paredes.md) com um levantamento manual. Antes de usar em orçamento, falta também a conferência do caderno vigente do SINAPI. Ver também a [regra de uso do IFC](Visualizacao-3D.md#volume-das-paredes-no-ifc).
- Decidir a retomada do validador da memória, a validação do agente de documentação e os cenários adicionais do Model Inspector.

O planejamento está no [roadmap](ROADMAP.md) e o backlog, nas [issues](https://github.com/Krsoliveira/Engineering-BIM/issues).

## Histórico da correção de cobertura em 24/12/2026

A correção de quantitativos IFC da cobertura foi integrada à main no PR #41 (92b8ad4), instalada como padrão no Revit 2026 e validada em nova cópia do RES-001. Caminho, hashes e versão informativa das DLLs carregadas conferidos; exportações V01/V02 e preservação do RVT original aprovadas. Release: artifacts/releases/revit/vis-004-roof-92b8ad4/EngineeringBim.

139 testes locais passaram. CI de PR/main e SBOM portátil passaram; dois testes com IFCs privados são executados localmente. IA Memory com 87 registros, validade DRAFT e validador pausado. Issue #9 com critérios atendidos; próximas pendências estão no [roadmap](ROADMAP.md) e no [IA Memory](../memory/observations/EBIM-OBS-0011.md). O erro de fixture LF/CRLF foi corrigido e registrado em EBIM-ERR/LES/REG-0014.

## Estado histórico em 21/12/2026

- VIS-003 e VIS-004 estão integradas à main. O [PR 18](https://github.com/Krsoliveira/Engineering-BIM/pull/18) foi integrado no commit `978ee30`.
- No piloto RES-001 R01, o plugin exportou V01 e V02 para PNG e IFC4RV. A configuração temporária do template IFC incluiu propriedades e quantitativos associados às paredes. A V01 apresentou 58 conjuntos de propriedades e 16 de quantitativos. A V02 apresentou 50 e 13.
- O build Release passou sem avisos e os 102 testes passaram com o IFC do piloto informado. Sem esse arquivo, a regressão de IFC real é ignorada. Os dois runs de CI do commit aa814aa passaram e geraram o SBOM portátil.
- A versão validada foi registrada como padrão no perfil local do Revit 2026 em `artifacts/releases/revit/vis-004-ifc-aa814aa`. O manifesto anterior e o recibo de instalação estão preservados nessa pasta. O registro foi conferido por XML e hashes. Não houve nova abertura do Revit após o registro.
- O IA Memory contém 69 entradas. O protocolo sintético EBIM-REG-0004 passou e o erro histórico EBIM-ERR-0004 permanece em investigação. O validador de integridade continua pausado.
- As cópias IFC foram abertas no BonsaiViewer. A V01 exibiu a cobertura e a V02 mostrou as paredes internas com a cobertura oculta. Uma parede em cada arquivo exibiu atributos e propriedades. A comparação dimensional independente e a validação dos valores para orçamento permanecem pendentes. V03 a V08 e níveis seguem planejados por projeto.

## Histórico da automação de níveis em 21/12/2026

O inventário foi integrado pelo PR 20 e a prévia pelo PR 36. No Revit 2026.5, a prévia identificou o nível existente, simulou um segundo pavimento e apontou conflito de cota. O RVT foi fechado sem salvar. A tolerância é de 1 mm e as cotas são relativas à origem do projeto. A criação segue na issue 17. As issues 21 a 35 organizam arquitetura e engenharia no [roadmap](ROADMAP.md).

## Histórico da criação de níveis e plantas em 21/12/2026

Nota de 24/12/2026: a criação foi integrada à main pelo PR #38 em 21/12/2026. A issue #17 registra corte, elevação e recorte 3D verificados em cópia do piloto e em cenário sintético de dois pavimentos. Faltam as cotas da próxima obra e a validação no modelo de produção.

A implementação na branch de criação foi validada em cópia do RES-001 no Revit 2026.5. A criação, repetição, rejeição de conflito e reversão de falha passaram. A cota extrema foi rejeitada pelos limites da API. Foram registrados os casos EBIM-ERR-0009 e 0010, com lições e regressões manuais. As cotas de teste não são cotas aprovadas de projeto. A validação de cortes e do fluxo em projetos adicionais permanece na issue 17.

## Histórico anterior à consolidação do piloto

O relato abaixo preserva o estado registrado em 18/12/2026 e suas evidências históricas.


**Referência em 18/12/2026 · Última entrega documental FND-006.C.4 · Próxima decisão sobre validação no Codex Desktop**

[Visão geral](PROJECT-OVERVIEW.md) · [Roadmap](ROADMAP.md) · [Histórico](CHANGELOG.md)

## Ao retomar

1. Confira o pedido atual e as instruções aplicáveis. A autorização de FND-006.C.4 cobre apenas PROJECT-STATUS.md, ROADMAP.md e CHANGELOG.md. Solicite aprovação antes de outra alteração ou de abrir nova sessão.
2. Se estiver validando a descoberta automática, registre primeiro as instruções recebidas na inicialização, antes de consultar manualmente o [AGENTS.md](../AGENTS.md). Se não houver evidência suficiente, marque a descoberta como inconclusiva.
3. Confira a pasta inicial, a solução, os ADRs pertinentes e a matriz. Em diagnóstico somente leitura, não execute ativação, restore, build, testes ou Revit.
4. Informe divergências entre este retrato e o ambiente. Um item planejado no roadmap não concede autorização para executá-lo.

## Ponto de parada

**Descoberta confirmada no CLI.** Em FND-006.C.2, uma sessão efêmera iniciada em `D:\Engineering-BIM\workspace` identificou o AGENTS.md antes de usar ferramentas. Reconheceu a missão, o perfil, os cinco níveis de autonomia, o isolamento e a arquitetura (AGT-VAL-001 a 006). O resultado se limita ao CLI nessa raiz.

**Continuidade independente pendente (AGT-VAL-007).** Em FND-006.C.3, as quatro leituras na sessão não interativa foram rejeitadas antes de o PowerShell iniciar. A sessão principal conseguiu consultar os documentos. A causa da exigência de aprovação para essas leituras ainda é desconhecida. O diagnóstico foi aprovado, mas a retomada independente segue sem comprovação.

**Próxima decisão.** Solicitar autorização para validar a retomada em uma sessão interativa do Codex Desktop na mesma raiz, somente leitura, com sandbox ativo e sem confiança permanente. Aplicar os [critérios do roadmap](ROADMAP.md). Nenhuma nova sessão está autorizada por este registro.

## Requisitos adicionados ao planejamento

O IA Memory será exclusivo do Engineering-BIM. O agente de documentação deverá conferir a continuidade ao encerrar cada etapa. Todo erro não óbvio deve gerar um teste de regressão e uma lição vinculada no IA Memory. Ambos os recursos aguardam implementação autorizada. Ver os [casos iniciais no histórico](CHANGELOG.md).

## Evidências e limites

| Evidência | Resultado e alcance |
|---|---|
| Referência histórica de FND-006.D | Sete projetos na solução, SDK 10.0.405, Microsoft Testing Platform e 25 ADRs. Nenhum novo build ou teste nesta etapa |
| Última validação Release, FND-005.B.3.C.2 | 0 erros, 0 avisos, 26 testes aprovados, nenhum ignorado. Inventário SHA-256 para quatro DLLs, quatro PDBs e um arquivo de dependências |
| Registro, FND-005.B.3.C.3 | Manifesto por usuário em `%APPDATA%\Autodesk\Revit\Addins\2026\EngineeringBim.addin` no perfil real. GUID `c10a5952-097c-49d3-98d9-a49e794deaf3` |
| Carregamento, FND-005.B.3.C.4.A | Contexto EngineeringBim.Revit2026. Engineering BIM e pyRevit iniciaram sem erro registrado. DLLs sem assinatura, opção “Carregar uma vez” |
| Teste funcional, FND-005.B.3.C.4.B | Projeto1 vazio, métrico, sem compartilhamento. Comando exibiu versão 2026.5.10 e build 26.5.10.38. Documento fechado sem salvar |

O estado atual do processo Revit e a confiança no próximo carregamento não foram verificados nesta etapa. Não conceder confiança permanente. Permanecem sem validação funcional famílias, modelos compartilhados, troca de documentos, tratamento de falhas e reinicialização. Nenhum projeto residencial foi usado no teste.

## Pontos de atenção

O registro de distribuição e o teste funcional ocorreram depois da matriz experimental e dos primeiros ADRs. Consulte o [histórico](CHANGELOG.md) para interpretar pendências antigas. A cada nova build Autodesk, revalide compatibilidade antes de implantar. Não considerar a pasta de distribuição um backup dos modelos.
