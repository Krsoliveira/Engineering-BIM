# Estado de implementação dos ADRs

Revisão em 24/12/2026, sobre a main `e821dba`. As decisões originais permanecem nos [ADRs 001 a 015](../governance/decisions/ADR-001-015.md) e [016 a 025](../governance/decisions/ADR-016-025.md). As decisões 026 e 027, aceitas em 25/12/2026, estão em [arquivo próprio](../governance/decisions/ADR-026-027.md). A decisão 028, da mesma data, está em [ADR-028](../governance/decisions/ADR-028.md), e a 029, sobre a fase das paredes, em [ADR-029](../governance/decisions/ADR-029.md). Os estados abaixo descrevem a implementação observada nessa revisão.

| ADR | Estado | Evidência ou limite |
|---|---|---|
| 001 | Implementado | Projetos Domain, Application, Revit e Host separados |
| 002 | Parcial | Módulos atuais organizados por funcionalidade. Novas disciplinas dependem de demanda |
| 003 | Implementado | Contratos de leitura em Application e adaptador Revit |
| 004 | Implementado | .NET 10 e C# 14 nas propriedades dos projetos |
| 005 | Parcial | Diálogo WPF modal existente. MVVM e interface modeless seguem planejados |
| 006 | Implementado | Domain e Application sem referência Autodesk |
| 007 | Implementado | Composição explícita no Host |
| 008 | Implementado | xUnit e testes de arquitetura executados localmente e no CI |
| 009 | Parcial | Conversão de posições na exportação. Cálculos de engenharia ainda exigem casos e tolerâncias. A unidade dos contratos de cotas foi revista no [ADR-026](../governance/decisions/ADR-026-027.md) |
| 010 | Implementado | SDK e caches isolados no D |
| 011 | Parcial | Build 26.5.10.38 validado. Outras builds exigem nova verificação |
| 012 | Implementado no escopo inicial | Cinco comandos de consulta são somente leitura. A criação de níveis, as vistas e a exportação usam transação; a configuração temporária da exportação é revertida. A decisão posterior exigida para escrita está no [ADR-027](../governance/decisions/ADR-026-027.md) |
| 013 | Implementado | Identificadores em inglês e documentação em português |
| 014 | Parcial | O perfil municipal registra fonte, dispositivo e vigência, sem regra real cadastrada. Regras normativas de cálculo ainda não implementadas |
| 015 | Parcial | Model Inspector, inventário, prévia e criação de níveis implementados. Consulta geral de elementos e quantitativos pendente |
| 016 | Implementado | Adapter e Host em projetos separados |
| 017 | Parcial | Contexto separado no manifesto. Convivência com pyRevit observada na validação inicial |
| 018 | Implementado localmente | Manifesto por usuário do Revit 2026 |
| 019 | Implementado localmente | Distribuição no D com hashes e backup do manifesto |
| 020 | Implementado | Documento obtido por execução de comando |
| 021 | Implementado | Serviços instanciados explicitamente por comando |
| 022 | Implementado no escopo atual | API usada no contexto dos comandos Revit |
| 023 | Planejado | Nenhuma janela modeless ou ExternalEvent implementado |
| 024 | Parcial | Manifestos de outros plugins preservados nos testes realizados. Outras combinações seguem sem validação |
| 025 | Implementado | Testes portáteis e SBOM no CI. Build Autodesk permanece local |
| 026 | Implementado no escopo atual | Contratos de cotas em milímetros. A conversão para cálculo será feita e testada com o primeiro cálculo que usar cotas |
| 027 | Implementado no escopo atual | Regras na criação de níveis e na geração de vistas, com testes automatizados e validação em cópia do RES-001. Modelo compartilhado continua recusado |
| 028 | Parcial | Regras 1, 2, 6, 7 e 8 aplicadas pelo [levantamento de paredes](Levantamento-Paredes.md), com testes automatizados e validação em cópia do RES-001. Faltam vergas, revestimento e comparação manual |
| 030 | Implementado no escopo atual | Leitura das medidas, cálculo, prévia e comandos Prévia de paredes e Criar paredes, com testes automatizados do núcleo e validação no Revit em 25/12/2026. Fora do escopo: vários pavimentos por arquivo, paredes curvas ou em camadas, portas e janelas de família |
| 031 | Implementado no escopo atual | Leitura de `.xlsx`, conversão das abas, planilha em branco e exemplo, conforme o [ADR-031](../governance/decisions/ADR-031.md), com testes automatizados e validação no Revit em 25/12/2026. Sem teste com planilhas salvas por outros programas |
| 032 | Implementado no escopo atual | Pisos pelo contorno externo das paredes, com aba Pisos, campo `floors`, prévia e criação no botão Criar paredes e pisos, conforme o [ADR-032](../governance/decisions/ADR-032.md), com testes automatizados e validação no Revit em 25/12/2026. Fora do escopo: piso por ambiente, inclinação, furos e várias camadas |
| 034 | Proposto, com código | Alturas por pavimento no perfil e comparação com níveis, paredes e pisos, conforme o [ADR-034](../governance/decisions/ADR-034.md), com testes automatizados do núcleo. Sem compilação com as DLLs nem validação no Revit. Viga, beiral e cobertura não são comparados |

As evidências estão na [solução](../EngineeringBim.slnx), nos [adaptadores](../src/EngineeringBim.Revit), no [Host](../src/EngineeringBim.Revit.Host), nos [testes](../tests) e no [workflow](../.github/workflows/ci.yml). A revisão registra o estado de implementação sem alterar as decisões aprovadas.
