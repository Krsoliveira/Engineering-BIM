# Governança no GitHub

## Estado em 25/12/2026

- O [repositório](https://github.com/Krsoliveira/Engineering-BIM) é público desde 25/12/2026, com [licença MIT](../LICENSE). Tudo o que for enviado, inclusive o histórico, fica visível para qualquer pessoa.
- A main exige o check `portable-tests`, também para administradores, e não aceita envio forçado nem exclusão.
- A varredura de segredos e o bloqueio de push com segredo do GitHub estão ligados. Eles não substituem a revisão antes do envio.

## Estado em 21/12/2026

O repositório, então privado, usa a main como destino de integração. O [PR 18](https://github.com/Krsoliveira/Engineering-BIM/pull/18) foi integrado no commit `978ee30` após a aprovação do CI do commit `aa814aa`. A continuidade segue em PR próprio.

## Fluxo de revisão e versionamento

- Trabalhar em branches de assunto, como `feature/*`, `fix/*`, `docs/*` e `chore/*`.
- Abrir pull request para a main com objetivo, evidências dos testes, riscos e links das issues. Revisar as mudanças conforme o risco e verificar o CI antes da integração.
- Preservar os commits e o histórico da main. Manter backups dos modelos e das distribuições fora do Git, conforme as regras de acesso do projeto.
- Usar a convenção [Semantic Versioning](https://semver.org/) para versões distribuídas. Registrar incompatibilidades, funcionalidades e correções nas notas. Antes de 1.0, indicar mudanças incompatíveis explicitamente.
- A proteção efetiva depende das regras configuradas no GitHub. As opções disponíveis estão na [documentação do GitHub](https://docs.github.com/en/repositories/configuring-branches-and-merges-in-your-repository/managing-protected-branches/about-protected-branches). Nenhuma regra remota foi alterada na revisão de 21/12/2026.

## Backlog

Acompanhe os critérios nas [issues abertas](https://github.com/Krsoliveira/Engineering-BIM/issues). O [roadmap](ROADMAP.md) resume as etapas e o [estado](PROJECT-STATUS.md) registra os resultados locais.

- [#1 Revisão de conteúdo](https://github.com/Krsoliveira/Engineering-BIM/issues/1)
- [#2 Agente de documentação](https://github.com/Krsoliveira/Engineering-BIM/issues/2)
- [#4 Validador da memória](https://github.com/Krsoliveira/Engineering-BIM/issues/4) e [#5 Encerramento de erros](https://github.com/Krsoliveira/Engineering-BIM/issues/5)
- [#6 Leitura no Codex CLI](https://github.com/Krsoliveira/Engineering-BIM/issues/6)
- [#7 Continuidade e ADRs](https://github.com/Krsoliveira/Engineering-BIM/issues/7)
- [#9 Exportação do piloto](https://github.com/Krsoliveira/Engineering-BIM/issues/9) e [#10 Próximas vistas](https://github.com/Krsoliveira/Engineering-BIM/issues/10)
- [#11 Model Inspector](https://github.com/Krsoliveira/Engineering-BIM/issues/11)
- [#12 Primeira release](https://github.com/Krsoliveira/Engineering-BIM/issues/12)
- [#13 Revisão e versionamento](https://github.com/Krsoliveira/Engineering-BIM/issues/13)
- [#14 Arquivos bloqueados](https://github.com/Krsoliveira/Engineering-BIM/issues/14)
- [#17 Níveis](https://github.com/Krsoliveira/Engineering-BIM/issues/17)

## Revisão de conteúdo

A revisão local de 21/12/2026 examinou os 156 arquivos rastreados em aa814aa. Não foram encontrados modelos, bibliotecas Autodesk ou chaves pelas extensões verificadas. Buscas por padrões conhecidos de credenciais, e-mails e caminhos de perfis Windows não encontraram ocorrências. A busca não substitui revisão humana de dados sensíveis ou do histórico completo do Git.

## Integração contínua e release

O workflow executa os testes portáteis e armazena o SBOM portátil por 14 dias. A compilação Autodesk e a validação funcional exigem o Revit local. Antes da primeira release formal, conferir compatibilidade, notas, artefatos e ausência de modelos, credenciais e DLLs Autodesk. A publicação requer autorização específica.
