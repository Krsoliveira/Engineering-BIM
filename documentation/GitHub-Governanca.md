# Governança no GitHub

## Estado

O repositório privado [Engineering-BIM](https://github.com/Krsoliveira/Engineering-BIM) foi criado. O Git local está na branch main e aponta para origin. O histórico Git registra os commits. A revisão de conteúdo e as regras de branch são acompanhadas nas issues de governança.

Foram criadas 10 labels específicas. O repositório contém 20 labels ao incluir as padrões, 3 milestones e 14 issues abertas. Os modelos de issues, o modelo de pull request e o workflow fazem parte dos arquivos versionados.

## Organização

- A raiz do repositório é workspace. Ferramentas, caches, modelos e distribuições ficam fora dela.
- As labels type:feature, type:fix, type:debt, type:docs, type:test, type:security, type:release e type:decision identificam o tipo de trabalho. As labels priority:high e priority:medium indicam prioridade.
- Os milestones são Governança inicial, Visualização residencial e Primeira release.
- Mudanças devem passar por pull requests e revisão proporcional ao risco. Regras de proteção da branch ainda precisam ser definidas após o primeiro envio.

## Backlog

Acompanhe os critérios e resultados nas [issues do GitHub](https://github.com/Krsoliveira/Engineering-BIM/issues). A relação inicial está abaixo.

- [#1 Revisar conteúdo antes do primeiro envio](https://github.com/Krsoliveira/Engineering-BIM/issues/1)
- [#2 [FND-007] Validar o agente de documentação no Codex](https://github.com/Krsoliveira/Engineering-BIM/issues/2)
- [#3 [FND-010] Validar o workflow de testes portáteis](https://github.com/Krsoliveira/Engineering-BIM/issues/3)
- [#4 [MEM-004] Implementar o validador de integridade da memória](https://github.com/Krsoliveira/Engineering-BIM/issues/4)
- [#5 [EBIM-ERR-0003] Impedir encerramento prematuro de erros](https://github.com/Krsoliveira/Engineering-BIM/issues/5)
- [#6 [EBIM-ERR-0002] Investigar a leitura no Codex CLI não interativo](https://github.com/Krsoliveira/Engineering-BIM/issues/6)
- [#7 [FND-006] Revisar continuidade e estados dos ADRs](https://github.com/Krsoliveira/Engineering-BIM/issues/7)
- [#8 [VIS-003] Automatizar a criação e atualização de V01 e V02](https://github.com/Krsoliveira/Engineering-BIM/issues/8)
- [#9 [VIS-004] Exportar e validar as vistas do piloto](https://github.com/Krsoliveira/Engineering-BIM/issues/9)
- [#10 [RES-001] Planejar as próximas vistas e estudos da ampliação](https://github.com/Krsoliveira/Engineering-BIM/issues/10)
- [#11 [FND-005] Ampliar a validação funcional do Model Inspector](https://github.com/Krsoliveira/Engineering-BIM/issues/11)
- [#12 [RELEASE] Preparar a primeira versão formal](https://github.com/Krsoliveira/Engineering-BIM/issues/12)
- [#13 [FND-009] Definir o fluxo de revisão e versionamento](https://github.com/Krsoliveira/Engineering-BIM/issues/13)

- [#14 Validar a leitura de arquivos bloqueados](https://github.com/Krsoliveira/Engineering-BIM/issues/14)

## Integração contínua

O workflow ci.yml restaura os três projetos portáteis em modo bloqueado e os testa em Release. A execução local aprovou 26 testes, sem falhas ou ignorados. A execução no GitHub depende do primeiro envio e ainda não foi validada.

A compilação completa e a validação no Revit dependem das DLLs Autodesk locais e de autorização própria.

## Release

Antes de publicar, conferir versão, notas, testes, compatibilidade por build do Revit e conteúdo dos artefatos. Excluir DLLs Autodesk, modelos e dados sensíveis. A distribuição local existente não é uma release publicada no GitHub.

## Primeiro envio

A verificação preliminar de padrões de credenciais não encontrou ocorrências nos candidatos locais. Ela não substitui a revisão de conteúdo. Revisar os arquivos antes do primeiro commit e solicitar autorização para enviar ao repositório privado.
