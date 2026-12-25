# Engineering-BIM | Visão geral

[Estado e retomada](PROJECT-STATUS.md) · [Roadmap](ROADMAP.md) · [Histórico](CHANGELOG.md) · [Instruções](../AGENTS.md)

## Objetivo

Aprender C# e a Revit API ao desenvolver ferramentas BIM para Engenharia Civil. O primeiro produto é o Model Inspector. A ampliação residencial é o caso de estudo para arquitetura, estruturas, fundações, instalações, compatibilização, quantitativos e orçamento. O piloto já possui V01 e V02 em uma cópia de trabalho. A prova inicial do Model Inspector usou um projeto vazio.

O usuário tem formação em ADS e experiência com Java, Python e JavaScript. Em desenvolvimento autorizado, combinar Executor e Mentor. Explicar a decisão técnica e sua aplicação na engenharia. Usar português brasileiro na comunicação e inglês nos identificadores. O [AGENTS.md](../AGENTS.md) define os cinco níveis de aprovação e os limites de atuação.

## Onde trabalhar

| Local relativo a `D:\Engineering-BIM` | Finalidade |
|---|---|
| `workspace` | Raiz da [solução](../EngineeringBim.slnx), instruções, código, testes e governança |
| `.tools\dotnet` e `.cache` | SDK e dados temporários isolados por processo |
| `sandbox` | Experimentos e modelos descartáveis autorizados |
| `projects\RES-001-Ampliacao-Residencial` | Estrutura reservada ao estudo residencial. Preservar originais |
| `artifacts\releases\revit\vis-004-ifc-aa814aa\EngineeringBim` | Distribuição local, separada da saída de compilação |

Para desenvolvimento autorizado, ativar [Activate-EngineeringBIM.ps1](../scripts/Activate-EngineeringBIM.ps1) em PowerShell dedicado. O script redireciona APPDATA e LOCALAPPDATA para o D:. Em uma sessão de Revit autorizada, usar o perfil real do Windows fora desse terminal. Preservar configurações globais, Cursor, Claude Code e pyRevit.

## Como o Model Inspector funciona

1. O Host registra a aba **Engineering BIM**, o painel **Diagnóstico** e o botão **Model Inspector**. O comando usa `TransactionMode.ReadOnly`.
2. O Host monta as dependências por execução. O leitor obtém o documento ativo em contexto válido da Revit API e converte seus dados em um record independente.
3. Application trata título vazio e ausência de documento. O Host exibe título, versão, build, tipo e compartilhamento em um TaskDialog. A consulta não salva o modelo.

| Biblioteca | Responsabilidade e referências diretas de projeto |
|---|---|
| Domain | Regras de engenharia. Sem referências de projeto |
| Application | Casos de uso, contratos e DTOs. Referencia Domain |
| Revit | Adaptador Autodesk. Referencia Application |
| Revit.Host | Ribbon, comandos e composição. Referencia Application e Revit |

O núcleo usa `net10.0`. Os dois projetos Autodesk usam `net10.0-windows`, x64 e C# 14. Consultar [configuração Autodesk](../src/Revit.Build.props) e [matriz por build](Matriz-Compatibilidade.md). Evitar copiar RevitAPI e RevitAPIUI para a distribuição.

## Referências para manutenção

- [Estado de implementação dos ADRs](Estado-ADRs.md) e [ADRs 001–015](../governance/decisions/ADR-001-015.md) e [ADRs 016–025](../governance/decisions/ADR-016-025.md), além dos [ADRs 026 e 027](../governance/decisions/ADR-026-027.md), do [ADR 028](../governance/decisions/ADR-028.md), do [ADR 029](../governance/decisions/ADR-029.md) e do [ADR 030](../governance/decisions/ADR-030.md), registram decisões e o estágio de implementação na data de cada registro.
- [global.json](../global.json) seleciona SDK e Microsoft Testing Platform. [Directory.Build.props](../Directory.Build.props) define propriedades comuns. [Directory.Packages.props](../Directory.Packages.props) centraliza versões e [NuGet.Config](../NuGet.Config) define a fonte e o cache.
- Os testes de Domain, Application e arquitetura são independentes da execução do Revit. A solução completa requer as bibliotecas Autodesk locais. Para engenharia, documentar unidades, hipóteses, limites, normas consultadas e revisão técnica antes de qualquer uso executivo.
