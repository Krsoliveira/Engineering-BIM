# Acerto | Consulta do Model Inspector em projeto temporário vazio

## Metadados para o índice

```json
{
  "id": "EBIM-SUC-0007",
  "type": "success",
  "path": "successes/EBIM-SUC-0007.md",
  "status": "DRAFT",
  "title": "Consulta do Model Inspector em projeto temporário vazio",
  "stage": "FND-005.B.3.C.4.B",
  "category": "validação funcional",
  "context": "Revit 2026.5.10, build 26.5.10.38, projeto métrico",
  "createdOn": "2026-12-18",
  "updatedOn": "2026-12-18",
  "validity": "DRAFT",
  "tags": [
    "revit",
    "model-inspector"
  ],
  "evidence": [
    "../documentation/CHANGELOG.md",
    "../documentation/PROJECT-STATUS.md"
  ],
  "relatedDecisions": [
    "ADR-012",
    "ADR-015",
    "ADR-020"
  ],
  "relatedRecords": [],
  "relatedErrors": [],
  "relatedLessons": [],
  "relatedRegressions": []
}
```

## Resultado reproduzível

O objetivo era consultar o documento ativo sem salvar alterações. No Projeto1 vazio e métrico, o botão Model Inspector abriu o TaskDialog. O comando identificou o projeto sem compartilhamento e exibiu a versão 2026.5.10 e a build 26.5.10.38. O documento temporário foi fechado sem salvar.

A evidência cobre um projeto vazio local. Modelos compartilhados, documentos de família e ausência de documento ativo continuam fora do cenário verificado.

## Reutilização

Em validação autorizada, usar um novo projeto temporário métrico sem compartilhamento. Confirmar o documento ativo, acionar o comando e comparar a resposta com as propriedades conhecidas do projeto e a versão instalada. Fechar sem salvar. Revisar o cenário se o comando passar a consultar outros tipos de documento.

## Revisão

- [CHANGELOG.md](../../documentation/CHANGELOG.md)
- [PROJECT-STATUS.md](../../documentation/PROJECT-STATUS.md)

Em 18/12/2026, o assistente conferiu a documentação de FND-005.B.3.C.4.B durante MEM-003.C.2.B. Decisões relacionadas — ADR-012, ADR-015, ADR-020. A data de criação corresponde ao rascunho. O resultado é histórico e aguarda revisão antes de nova aplicação.
