# Quantitativos das partes da cobertura divergem da geometria IFC

## Metadados para o índice

```json
{
  "id": "EBIM-ERR-0013",
  "type": "error",
  "path": "errors/EBIM-ERR-0013.md",
  "status": "VALIDATED",
  "title": "Quantitativos das partes da cobertura divergem da geometria IFC",
  "stage": "VIS-004 / composição vertical RES-001",
  "category": "quantitativos IFC de cobertura",
  "context": "Revit 26.5.10.38; IFC4RV do plugin instalado; composição visual em cópia no D",
  "createdOn": "2026-12-24",
  "updatedOn": "2026-12-24",
  "validity": "DRAFT",
  "tags": [
    "revit",
    "ifc",
    "cobertura",
    "quantitativos",
    "geometria"
  ],
  "evidence": [
    "../../sandbox/RES001-alturas-20261224-055931/resultado-validacao.md",
    "../../sandbox/RES001-alturas-20261224-055931/auditoria-geometrica.json",
    "../../sandbox/RES001-alturas-20261224-055931/regressao-quantitativos-cobertura.json",
    "../../sandbox/IFC-cobertura-20261224-062417/resultado-validacao.md",
    "../../sandbox/IFC-cobertura-20261224-062417/validacao-final.json",
    "../../sandbox/IFC-cobertura-20261224-062417/regressao-quantitativos-cobertura.json",
    "../../sandbox/IFC-publicacao-20261224-064631/resultado-instalacao.md",
    "../../sandbox/IFC-publicacao-20261224-064631/validacao-final.json",
    "../../sandbox/IFC-publicacao-20261224-064631/installation-receipt.json"
  ],
  "relatedDecisions": [],
  "relatedRecords": [
    "EBIM-OBS-0011"
  ],
  "relatedErrors": [],
  "relatedLessons": [
    "EBIM-LES-0013"
  ],
  "relatedRegressions": [
    "EBIM-REG-0013"
  ],
  "severity": "MEDIUM",
  "nonObvious": true
}
```

## Registro e verificação

A geometria das duas águas no IFC V01 tem 2,326391197 m³ por parte, mas cada NetVolume/GrossVolume declara 0,216128814 m³. NetArea também diverge. A soma geométrica de 4,652782393 m³ coincide com o volume nativo do Revit; o IfcRoof declara área correta e não declara volume. O modelo anterior já possui divergência análoga. Não atribuir causa ao novo fechamento sem investigação. Gravidade MEDIUM pelo risco de orçamento incorreto. Não houve correção do exportador nesta etapa. A reprodução automatizada detectou o problema; erro permanece em investigação.


## Correção validada — candidato de 24/12/2026

A assinatura foi associada à dupla chamada UnitUtil.ScaleArea na fonte oficial da Autodesk Release_26.x.x. O fator 0,09290304 coincide com a razão observada de área e volume incorretos. Não é defeito dimensional do RVT: geometria IFC e volume nativo concordam. A DLL Autodesk não foi substituída.

Implementado IfcRoofQuantityCorrection no fluxo do projeto, com recálculo a partir do perfil/extrusão, conferência de unidades e assinatura, recusa de aberturas/casos não suportados e preservação de IFC bruto, geometria e GUIDs. A exportação real pelo candidato e a auditoria independente passaram: duas águas com 19,386593306 m² e 2,326391197 m³ cada. A regressão EBIM-REG-0013 agora é PASSED. Estado VALIDATED limita-se ao candidato testado. Não foi encerrado administrativamente nem instalado como padrão; publicação/integração permanece pendente de autorização.


## Publicação e instalação padrão validadas em 24/12/2026

Publicação e instalação confirmadas pelo PR #41, commit de código 92b8ad4. A versão padrão foi revalidada em nova cópia/sessão no Revit; caminho, hashes e versão informativa das DLLs conferiram. A regressão de quantitativos passou novamente. O CI de PR e main passou, incluindo SBOM. A teoria LF/CRLF também passou no CI. Estados VALIDATED/PASSED limitados aos cenários documentados; validade DRAFT mantida.

Testes locais finais: 139 passaram sem ignorados. CI: 137 passaram e dois testes com IFCs privados foram ignorados; ambos passaram localmente. IA Memory com 87 registros e validador pausado. Evidências: [resultado-instalacao.md](../../../sandbox/IFC-publicacao-20261224-064631/resultado-instalacao.md). A pendência de instalar a correção descrita nas seções históricas anteriores está resolvida.
