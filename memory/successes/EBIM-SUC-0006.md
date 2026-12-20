# Acerto | Registro por usuário e carregamento do complemento com preservação dos manifestos

## Metadados para o índice

```json
{
  "id": "EBIM-SUC-0006",
  "type": "success",
  "path": "successes/EBIM-SUC-0006.md",
  "status": "DRAFT",
  "title": "Registro por usuário e carregamento do complemento com preservação dos manifestos",
  "stage": "FND-005.B.3.C.4.A",
  "category": "integração",
  "context": "FND-005.B.3.C.3 e C.4.A, Revit 2026 e pyRevit",
  "createdOn": "2026-12-18",
  "updatedOn": "2026-12-18",
  "validity": "DRAFT",
  "tags": [
    "revit",
    "manifesto"
  ],
  "evidence": [
    "../documentation/CHANGELOG.md",
    "../documentation/PROJECT-STATUS.md"
  ],
  "relatedDecisions": [
    "ADR-017",
    "ADR-018",
    "ADR-019",
    "ADR-024"
  ],
  "relatedRecords": [],
  "relatedErrors": [],
  "relatedLessons": [],
  "relatedRegressions": []
}
```

## Resultado reproduzível

O objetivo era carregar o Engineering BIM preservando as extensões instaladas. Em C.3, o manifesto por usuário apontou para os binários no disco D. A comparação anterior e posterior ao registro confirmou que os sete manifestos preexistentes permaneceram iguais.

Em C.4.A, a seleção de “Carregar uma vez” permitiu iniciar o Host sem confiança permanente. O contexto observado foi EngineeringBim.Revit2026. O journal registrou a criação do botão e a inicialização do pyRevit. A evidência cobre a inicialização observada e a integridade dos manifestos. As funções das demais extensões ficaram fora da verificação.

## Reutilização

Com autorizações específicas para registro e abertura do Revit, inventariar os manifestos do perfil real antes e depois do registro. Conferir o destino do novo manifesto e interromper se houver alteração inesperada. Na abertura autorizada, verificar o contexto, o botão e o journal. Reavaliar ao trocar a versão ou o conjunto de plugins.

## Revisão

- [CHANGELOG.md](../../documentation/CHANGELOG.md)
- [PROJECT-STATUS.md](../../documentation/PROJECT-STATUS.md)

Em 18/12/2026, o assistente conferiu a documentação de FND-005.B.3.C.4.A durante MEM-003.C.2.B. Decisões relacionadas — ADR-017, ADR-018, ADR-019, ADR-024. A data de criação corresponde ao rascunho. O resultado é histórico e aguarda revisão antes de nova aplicação.
