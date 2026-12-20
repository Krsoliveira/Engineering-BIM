# Acerto | Distribuição de nove artefatos Release com conferência SHA-256

## Metadados para o índice

```json
{
  "id": "EBIM-SUC-0005",
  "type": "success",
  "path": "successes/EBIM-SUC-0005.md",
  "status": "DRAFT",
  "title": "Distribuição de nove artefatos Release com conferência SHA-256",
  "stage": "FND-005.B.3.C.2",
  "category": "distribuição",
  "context": "Engineering BIM para Revit 2026.5.1, distribuição no disco D",
  "createdOn": "2026-12-18",
  "updatedOn": "2026-12-18",
  "validity": "DRAFT",
  "tags": [
    "release",
    "sha256"
  ],
  "evidence": [
    "../documentation/CHANGELOG.md",
    "../documentation/PROJECT-STATUS.md"
  ],
  "relatedDecisions": [
    "ADR-019"
  ],
  "relatedRecords": [],
  "relatedErrors": [],
  "relatedLessons": [],
  "relatedRegressions": []
}
```

## Resultado reproduzível

O objetivo era entregar os arquivos compilados sem incluir as DLLs da Autodesk. Após o inventário e a recompilação Release, a equipe conferiu a cópia por SHA-256. A entrega continha quatro DLLs, quatro PDBs e um arquivo de dependências. A compilação registrou zero erros e zero avisos, com 26 testes aprovados e nenhum ignorado.

A comparação dos hashes verificou a integridade da cópia naquela entrega. O carregamento do complemento exigiu validação separada.

## Reutilização

Em distribuição autorizada, listar os arquivos esperados para a revisão, excluir RevitAPI.dll e RevitAPIUI.dll e comparar caminhos relativos, quantidades e hashes entre origem e destino. Investigar divergências antes do registro. Rever a lista quando as dependências mudarem.

## Revisão

- [CHANGELOG.md](../../documentation/CHANGELOG.md)
- [PROJECT-STATUS.md](../../documentation/PROJECT-STATUS.md)

Em 18/12/2026, o assistente conferiu a documentação de FND-005.B.3.C.2 durante MEM-003.C.2.B. Decisões relacionadas — ADR-019. A data de criação corresponde ao rascunho. O resultado é histórico e aguarda revisão antes de nova aplicação.
