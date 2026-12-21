# Engineering-BIM | Estado e retomada

## Estado atual do piloto e da governança

- VIS-002 / RES-001 — O RVT de trabalho contém V01 axonométrica com cobertura e V02 superior com cobertura oculta. A V02 foi conferida visualmente com cama, sofá, mesa, duas cadeiras, escrivaninha e cadeira de escritório. O arquivo foi salvo em sandbox/models/RES-001-V01-V02.rvt.
- O DWG aprovado e o template foram preservados e seus hashes conferidos. A cota 520 corresponde a 5,20 m. O avanço lateral simétrico e medidas de mobiliário e outros detalhes foram adotados como premissas visuais conforme autorização. O piloto não constitui projeto executivo.
- VIS-003 integrada à main com 44 testes portáteis aprovados no CI e validação funcional e visual local. VIS-004.C exportou PNG e IFC no piloto e validou a V02 centralizada pelo plugin no Revit. A inspeção IFC em visualizador independente segue pendente. V03 a V08 e a configuração de níveis seguem em planejamento.
- O IA Memory contém registros do piloto em DRAFT. O validador continua pausado e as regressões anteriores continuam planejadas. O agente local de documentação está definido em .codex/agents/documentation.toml. Sua descoberta no cliente ainda precisa ser confirmada quando uma sessão autorizada o carregar.
- O [repositório privado no GitHub](https://github.com/Krsoliveira/Engineering-BIM) tem a main protegida. O CI aprovou 44 testes portáteis após a VIS-003 e gerou o SBOM portátil. A primeira release formal permanece pendente.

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
