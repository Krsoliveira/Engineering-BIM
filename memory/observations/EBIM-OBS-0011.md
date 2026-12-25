# Observação | Evidências da validação IFC do piloto RES-001 R01

## Metadados para o índice

```json
{
  "id": "EBIM-OBS-0011",
  "type": "observation",
  "path": "observations/EBIM-OBS-0011.md",
  "status": "DRAFT",
  "title": "Evidências da validação IFC do piloto RES-001 R01",
  "stage": "VIS-004",
  "category": "exportação IFC",
  "context": "Revit 2026.5.10.38, exportação IFC4RV das vistas gerenciadas do piloto",
  "createdOn": "2026-12-21",
  "updatedOn": "2026-12-25",
  "validity": "DRAFT",
  "tags": [
    "revit",
    "ifc",
    "property-sets",
    "quantitativos",
    "exportação"
  ],
  "evidence": [
    "../src/EngineeringBim.Revit/VisualExports/RevitVisualExportService.cs",
    "../tests/EngineeringBim.Application.Tests/IfcExportRegressionTests.cs",
    "../../sandbox/IFC-dimensional-20261223-183806/conferencia-dimensional.md",
    "../../sandbox/IFC-dimensional-20261223-183806/resultado-dimensional.json",
    "../../sandbox/IFC-paredes-vaos-20261223-185235/conferencia-paredes-vaos.md",
    "../../sandbox/IFC-paredes-vaos-20261223-185235/resultado-validacao.json",
    "../../sandbox/IFC-paredes-vaos-20261223-185235/auditoria-geometrica.json",
    "../../sandbox/DWG-IFC-referencia-20261223-193601/conferencia-referencia.md",
    "../../sandbox/DWG-IFC-referencia-20261223-193601/comparacao-dwg-ifc.json",
    "../../sandbox/RES001-correcao-20261223-195806/resultado-e-proposta.md",
    "../../sandbox/RES001-correcao-20261223-195806/comparacao-dwg-ifc.json",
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
    "EBIM-ERR-0011",
    "EBIM-LES-0011",
    "EBIM-REG-0011",
    "EBIM-ERR-0012",
    "EBIM-LES-0012",
    "EBIM-REG-0012",
    "EBIM-ERR-0013",
    "EBIM-LES-0013",
    "EBIM-REG-0013",
    "EBIM-ERR-0014",
    "EBIM-LES-0014",
    "EBIM-REG-0014",
    "EBIM-OBS-0014"
  ],
  "relatedErrors": [
    "EBIM-ERR-0006"
  ],
  "relatedLessons": [
    "EBIM-LES-0006"
  ],
  "relatedRegressions": [
    "EBIM-REG-0006"
  ]
}
```

## Execução

Em 21/12/2026, o plugin candidato exportou V01 e V02 no Revit 2026.5.10.38, usando uma cópia descartável. O Revit foi fechado sem salvar. O hash da cópia e do modelo de origem permaneceu igual. O manifesto original do plugin foi restaurado com hash conferido.

| Vista | IfcPropertySet | IfcElementQuantity | IfcRelDefinesByProperties | IfcWall | IfcFurniture |
|---|---:|---:|---:|---:|---:|
| V01 | 58 | 16 | 74 | 6 | 7 |
| V02 | 50 | 13 | 63 | 6 | 7 |

## Arquivos de evidência

A execução local foi IFC-candidato-20261221T134411Z-fcc96e92. Os IFCs exportados apresentaram os seguintes hashes SHA-256.

- V01 81006b589e795cd853d372a2bdd5e81eff4cb1ea143809163ebc55a0fa896b60
- V02 34d99e6b9e8519bc7ad4fb67ac769fd879ad56bb9fd1efceceee719aba881ac5

## Verificação

A suíte de aplicação passou com 78 testes e nenhum ignorado em cada IFC. O teste de regressão detectou a ausência dos conjuntos no IFC anterior do plugin. A inspeção de geometria e a conferência de valores para orçamento permanecem pendentes. Os modelos e IFCs não foram incluídos no repositório.

## Conferência dimensional independente em 23/12/2026

Os IFCs V01 e V02 da nova exportação RES-001 R01, execução V01-V02-reteste-20261223-182459, foram abertos separadamente no BonsaiViewer 0.9.0post1. O piso IfcSlab com Tag 3004 e GlobalId 3nr18$NC9B7gSLysqkcOjN foi identificado e isolado apenas na visualização. A ferramenta Distance em modo Laser measure mediu a geometria das faces superior e lateral.

| Medida do piso | V01 | V02 | Quantidade declarada no IFC |
|---|---:|---:|---:|
| X | 5,200 m | 5,200 m | 5200 mm |
| Y | 5,200 m | 5,200 m | 5200 mm |
| Espessura Z | 0,150 m | 0,150 m | 150 mm |

A amostra passou na resolução exibida de 0,001 m, sem diferença entre as vistas ou entre geometria medida e quantidades declaradas. Essa resolução não comprova precisão submilimétrica. Os IFCs e o RVT original mantiveram seus hashes SHA-256. O visualizador foi fechado e nenhuma alteração foi feita no Revit nesta atividade.

A referência histórica 520 = 5,20 m é numericamente compatível com o piso. A correspondência entre os pontos originais da cota no DWG e as bordas deste elemento não foi rastreada nesta atividade. A conferência de paredes, vãos, alturas, mobiliário e valores para orçamento continua pendente. O resultado anterior sobre geometria pendente fica complementado apenas pela amostra acima. A validade do registro permanece DRAFT.

### Método para repetição e prevenção de leituras enganosas

Identificar o mesmo elemento pelo GlobalId e Tag, isolar sua apresentação, medir as extensões da face superior em X/Y e da face lateral em Z e comparar com Length/Width/Depth, aplicando a conversão mm para m. Guardar as capturas, o arquivo IFC e seus hashes. Em uma nova exportação, repetir em ambos os arquivos e registrar qualquer diferença na resolução disponível.

Uma tentativa entre dois cliques livres produziu 5,1458 m e pequeno desnível porque os pontos não eram os extremos. Essa leitura foi excluída do aceite. Não concluir que houve erro de escala por cliques sem encaixe verificado ou por medição de pixels. Também não usar a indicação automática Ceiling height desta sessão como pé-direito confirmado.

Consulte o [relatório dimensional e as capturas locais](../../../sandbox/IFC-dimensional-20261223-183806/conferencia-dimensional.md) e o [resultado estruturado](../../../sandbox/IFC-dimensional-20261223-183806/resultado-dimensional.json). O relatório contém o procedimento e os limites da amostragem.
## Paredes, alturas e vãos conferidos em 23/12/2026

A conferência foi ampliada para as seis paredes e os seis IfcOpeningElement presentes em cada IFC da exportação RES-001 R01 de 23/12/2026. A auditoria geométrica pontual leu os corpos Tessellation e SweptSolid, resolveu os posicionamentos locais e comparou dimensões geométricas, quantitativos IFC e vértices em coordenadas mundiais. Todos os oito cantos de cada abertura coincidiram com vértices do recorte na respectiva parede. Não houve diferença entre os vértices dos elementos correspondentes de V01 e V02 no cálculo executado. A tolerância computacional foi 0,001 mm, sem implicar precisão equivalente do levantamento ou projeto.

As paredes 2982/2983/2984/2985 medem 5050 mm de extensão local; as paredes 3209 e 3226 medem respectivamente 1251,590 mm e 2570,123 mm. Todas têm espessura geométrica de 150 mm. As alturas máximas são 4257,604 mm nas paredes 2982/2984, 3232,746 mm nas paredes 2983/2985 e 3020 mm nas paredes 3209/3226. Esses máximos não definem um pé-direito uniforme.

| Vão Tag | Parede | Largura × altura (mm) | Peitoril relativo à base da parede (mm) |
|---|---|---:|---:|
| 3518 | 2982 | 803,609 × 996,882 | 1112,366 |
| 3481 | 2983 | 851,047 × 2100 | 0 |
| 3274 | 2984 | 821,800 × 1003,236 | 1099,595 |
| 3375 | 2985 | 1492,858 × 1000 | 1100 |
| 3405 | 2985 | 773,409 × 998,237 | 1113,789 |
| 3552 | 3226 | 778,400 × 2100 | 0 |

A profundidade dos seis vãos é 150 mm. No BonsaiViewer 0.9.0post1, a amostra manual repetida em ambos os arquivos mediu a parede 2985 com 5,050 m de comprimento e 3,170 m na face externa escolhida, e o vão 3375 com 1,000 m de altura e 0,150 m de profundidade. Na V02, a medição da extremidade da parede mostrou 0,150 m de espessura e 3,233 m de altura. As larguras dos seis vãos foram conferidas pela análise numérica da geometria, sem afirmar medição manual de cada um no visualizador.

A conferência de consistência dimensional da exportação para essas seis paredes e seis vãos passou. Isso complementa a pendência registrada na seção anterior; a correspondência integral com o DWG, as premissas de projeto e as dimensões para execução continuam sem confirmação. Os recortes IFC não comprovam famílias de portas/janelas instaladas. Mobiliário e valores para orçamento permanecem fora desta validação. Os hashes dos IFCs e do RVT original foram preservados; o visualizador foi fechado, sem comandar o Revit ou alterar seu manifesto. A validade deste registro permanece DRAFT.

### Procedimento e aprendizado para repetição

Comparar pelo GlobalId, conferir a unidade mm, resolver os posicionamentos e usar o Body realmente exportado. Em paredes ajustadas à cobertura, conferir alturas locais separadamente do máximo de Qto Height. O comprimento local da parede de 5050 mm e a dimensão do piso de 5200 mm usam objetos e referências diferentes. Não tratar a diferença como perda automática de escala.

O script local auditar-geometria.cjs, executável com Node.js já instalado, verifica os casos geométricos desta amostra e recusa corpos não suportados. Não é um leitor IFC geral. As tentativas de clique em vazio, sem leitura numérica, foram excluídas do aceite. Nenhum erro de produto foi identificado nesta conferência.

Consulte o [relatório completo com tabelas, método e capturas](../../../sandbox/IFC-paredes-vaos-20261223-185235/conferencia-paredes-vaos.md), o [resultado resumido](../../../sandbox/IFC-paredes-vaos-20261223-185235/resultado-validacao.json) e a [auditoria geométrica reproduzível](../../../sandbox/IFC-paredes-vaos-20261223-185235/auditoria-geometrica.json).
## Referência DWG comparada em 23/12/2026 — divergências em revisão

A cópia do DWG aprovado foi aberta no AutoCAD 2027 em modo somente leitura. O atributo de arquivo também permaneceu somente leitura. A consulta identificou INSUNITS=0; a unidade foi estabelecida pela referência confirmada 520=5,20 m e pelos pontos geométricos das cotas 2A9B/2D3C, cuja distância é 5,2 unidades. Uma unidade geométrica representa um metro neste desenho; o valor numérico apresentado pela cota é 100 vezes a distância dos pontos. Não aplicar esse fator à geometria.

Foram extraídas 356 entidades, incluindo 27 cotas, pelo AutoCAD Core Console com /readonly, ssget e entget. A leitura ActiveX foi intermitente; a extração concluída está documentada em consulta-v2.scr e coreconsole-v2.txt. Não houve edição de entidades ou salvamento do DWG. A primeira tentativa de escrita da evidência usou terpri com argumento e foi rejeitada; write-line permitiu concluir o arquivo. O relatório registra essa intercorrência, sem atribuí-la ao produto Engineering BIM.

O contorno externo 5200 × 5200 mm, a espessura de 150 mm e a distância interna entre faces externas de 4900 mm conferem com os dois IFCs. A largura da fachada, medida separadamente, também é coerente com 5,20 m e permite consultar alturas por diferenças de Y da própria fachada.

As seis aberturas possuem diferenças frente às bordas desenhadas no DWG. As diferenças de largura IFC menos DWG são aproximadamente +3,6 mm (3518), −9,0 mm (3481), +21,8 mm (3274), −7,1 mm (3375), −26,6 mm (3405) e +18,4 mm (3552). Essas comparações usam vãos geométricos entre bordas, não as folhas nominais das portas: as etiquetas 80x210 e 70x210 convivem com intervalos desenhados de 860 e 760 mm. Foram registrados também deslocamentos das bordas, de até aproximadamente 62 mm nas aberturas comparadas.

Os planos médios das divisórias homólogas diferem aproximadamente +77 mm em X na parede 3209 e −80 mm em Y na parede 3226. As extensões das partições também precisam de reconciliação. A correspondência foi estabelecida pela posição e função no piloto; não existe associação formal automática entre entidades DWG e elementos BIM.

A fachada fornece aproximadamente 2,80 m do piso desenhado ao topo da parede, 3,00 m ao topo de viga, 3,08 m à linha superior do beiral estrutural e 4,28 m ao vértice inferior do telhado. São referências distintas das alturas locais e máximas do corpo IFC, e sua adoção exige confirmar a composição vertical e as premissas. A etiqueta 3460, 80x150x60, deve ser interpretada junto à janela 3932 da fachada, que mede aproximadamente 0,80 × 0,60 m, com base 1,50 m acima do piso desenhado. Não resolver automaticamente a ordem ou o significado desses números.

A consistência interna V01/V02 continua aprovada no escopo anterior; a fidelidade integral ao DWG não foi aprovada. Essas diferenças não demonstram falha de exportação. Nenhum RVT foi alterado. A issue 9 deve permanecer aberta para revisão das premissas e eventual correção em nova cópia autorizada. Não converter a aprovação anterior de premissas visuais em aceite executivo ou em aprovação automática das medidas do DWG.

### Repetição e prevenção

Usar handles das cotas e bordas, distinguir unidade geométrica de valor apresentado e comparar vãos geométricos com vãos geométricos. Conferir a escala da fachada separadamente pela largura rastreável antes de extrair alturas. Aplicar tolerância de comparação de 1 mm nesta consulta, considerando a precisão limitada da impressão de coordenadas. O script comparar-referencia.cjs preserva os casos que divergem, sem realinhar silenciosamente o modelo para forçar aprovação.

O [relatório de referência](../../../sandbox/DWG-IFC-referencia-20261223-193601/conferencia-referencia.md) e a [comparação estruturada](../../../sandbox/DWG-IFC-referencia-20261223-193601/comparacao-dwg-ifc.json) contêm pontos, handles, diferenças e procedimento. Os hashes do DWG original e cópia permanecem 983E45077BE01E76AAD32F940C9D0189F8631B9878ECB7A962B542E52BC91097, e o RVT original manteve seu hash anterior. A validade do registro permanece DRAFT.
## Correção parcial aplicada e revalidada em 23/12/2026

Após o usuário confirmar as referências de altura e a interpretação da janela do banheiro, foi criada RES001-correcao-20261223-195806/RES-001-R01-correcao.rvt. As duas divisórias foram reposicionadas e receberam extensões do DWG e altura de 2800 mm. Os seis recortes foram corrigidos, incluindo janela de 800 × 600 mm com peitoril de 1500 mm. A simulação 4a57f16c6e18 passou com reversão e a execução 8e92ed521981 confirmou a transação. Os IDs novos 9393–9398 estão vinculados externamente aos IDs de origem.

A cópia foi salva e o plugin real exportou V01/V02 para PNG e IFC4RV. Imagens e hashes do manifesto conferidos. Os novos IFCs mantiveram seis paredes e seis recortes, com vértices iguais entre as vistas. Os planos das divisórias coincidiram com o DWG e a maior diferença das bordas dos vãos foi aproximadamente 0,003 mm, abaixo da tolerância de comparação de 1 mm. A janela e os outros recortes passaram na conferência de largura, altura e peitoril. Os IDs de mobiliário foram preservados; circulação e adequação do mobiliário não foram validadas integralmente.

As alturas externas e a cobertura não foram alteradas. As quatro paredes externas estão unidas diretamente ao telhado e o modelo não tem vigas separadas. A referência aprovada de parede a 2800 mm, viga a 3000 mm, beiral estrutural a 3080 mm e vértice inferior do telhado a 4280 mm exige decidir a representação dos componentes adicionais. A proposta é separar corpo de parede, faixa visual de viga e fechamento superior sob a cobertura, apenas na cópia. Essa ampliação está descrita no relatório e aguarda aprovação. A issue 9 continua aberta.

O usuário também solicitou alturas explícitas por usuário e por projeto/pavimento. medidas-confirmadas.json é entrada local desta execução; não corresponde ao schema atual do perfil do plugin. A evolução do perfil reutilizável permanece na issue 21, sem adotar medidas globais deste piloto.

O problema não óbvio de Comments ausente em Opening gerou EBIM-ERR-0011, EBIM-LES-0011 e EBIM-REG-0011. A regressão somente leitura 6e8c739ac78a passou. O erro não foi encerrado. O inventário inicial teve falha de codificação ao serializar nomes localizados; a consulta numérica contornou o problema, sem comprovar uma correção geral do codec.

A sessão de correção 39112 foi encerrada, preservando a sessão anterior 6656. O DWG, o RVT original e o manifesto mantiveram seus hashes. A cópia fonte anterior coincidiu com o backup .0001 gerado antes da gravação. A cópia corrigida salva tem SHA-256 AC91D2C7E100588CCA37B7062B770343E94F335ABA4A415D664C335EE1E16CA7. Evidências e proposta em [resultado-e-proposta.md](../../../sandbox/RES001-correcao-20261223-195806/resultado-e-proposta.md). A validade permanece DRAFT.
A falha de serialização localizada também foi registrada em EBIM-ERR-0012 e EBIM-LES-0012, com protocolo EBIM-REG-0012 em PLANNED. A normalização geral de textos permanece pendente; o diagnóstico geométrico usou apenas dados numéricos.


## Composição vertical autorizada e validada em 24/12/2026

Esta etapa substitui a pendência de aprovação da composição vertical descrita na seção histórica anterior. A auditoria da interrupção confirmou que as entregas anteriores estavam persistidas. Em nova cópia RES001-alturas-20261224-055931/RES-001-R01-alturas.rvt, as seis paredes têm topo a 2800 mm; quatro faixas visuais cobrem 2800–3000 mm e quatro fechamentos seguem a cobertura. Beiral inferior 3080 mm e cumeeira inferior 4280 mm; espessura normal 120 mm. Componentes nativos Wall/IfcWall são visuais e não dimensionamento estrutural. Os seis vãos e sete móveis foram preservados. Simulação repetida e aplicação final 9db62eb16655 passaram sem falhas ou avisos; não houve duplicação.

Cópia salva, exportada pelo plugin real para PNG/IFC4RV e fechada. Auditoria STEP independente confirmou 14 paredes e seis aberturas em cada IFC; diferença de vértices entre vistas 0 mm. Comparação DWG: planos das divisórias coincidentes e bordas dos vãos com diferença máxima aproximada de 0,003 mm, tolerância 1 mm. As duas águas IFC conferiram com as alturas confirmadas e o volume nativo de 4,652782393 m³. Quatro artefatos conferiram com os hashes do manifesto, e os PNGs foram inspecionados. Original, fonte anterior, DWG, template e manifesto mantiveram hashes. Evidências em [resultado-validacao.md](../../../sandbox/RES001-alturas-20261224-055931/resultado-validacao.md).

Nova pendência: os quantitativos NetVolume/GrossVolume e NetArea das partes da cobertura divergem da geometria. A divergência já aparece na exportação anterior; causa não estabelecida. EBIM-ERR-0013 permanece INVESTIGATING, EBIM-LES-0013 DRAFT e EBIM-REG-0013 FAILED após reprodução automatizada. Não usar esses quantitativos para orçamento. A issue 9 continua aberta por essa pendência; nenhuma correção de código/publicação foi realizada. EBIM-REG-0012 continua PLANNED. A evolução de alturas explícitas na issue 21 permanece futura. Validade DRAFT mantida e validador pausado.


## Correção dos quantitativos validada em 24/12/2026

A pendência da seção histórica anterior foi corrigida no candidato local. A fonte oficial Autodesk Release_26.x.x apresenta dupla aplicação de ScaleArea nas partes extrudadas de cobertura, compatível com o fator 0,09290304 observado. A correção restrita na Application usa geometria, unidades e guardas antes de substituir NetArea/NetVolume/GrossVolume. Não depende de dimensões ou IDs fixos do piloto. O exportador preserva o IFC bruto e registra hashes e alterações por vista.

O comando real exportou novamente V01/V02 no Revit em cópia. Cada água passou a declarar 19,386593306 m² e 2,326391197 m³, conferindo com geometria independente. Total 4,652782393 m³, igual ao volume nativo. Somente seis entidades de quantitativos mudaram na V01; todas as demais entidades e GUIDs foram preservados. V02 não foi alterada pela correção. Paredes, vãos, alturas e comparação DWG passaram novamente. Os 138 testes passaram sem ignorados. RVT original/fonte/cópia, DWG, template e manifesto permaneceram intactos. Sessão de teste encerrada sem salvar modelo.

Evidências em [resultado-validacao.md](../../../sandbox/IFC-cobertura-20261224-062417/resultado-validacao.md). EBIM-ERR-0013 VALIDATED, EBIM-REG-0013 PASSED e lição DRAFT complementada. A validade geral continua DRAFT; o validador permanece pausado. A issue #9 ainda aguarda revisão/integração e atualização do plugin padrão: o manifesto foi restaurado à versão anterior, e não houve publicação de código. EBIM-REG-0012 e a evolução de alturas da issue #21 continuam pendências independentes.


## Publicação — regressão de portabilidade detectada pelo CI

O primeiro CI do PR #41 detectou preparação de fixture dependente de LF. A inserção da abertura foi corrigida por marcador estável, com verificação da inserção e teoria LF/CRLF. EBIM-ERR/LES/REG-0014 preservam falha, causa e teste. Nenhuma alteração no cálculo IFC foi necessária. O acompanhamento do CI e a instalação padrão continuam na etapa autorizada.


## Publicação e instalação padrão validadas em 24/12/2026

A correção foi integrada à main pelo PR #41, commit 92b8ad4, e instalada como padrão em artifacts/releases/revit/vis-004-roof-92b8ad4. Nova sessão Revit confirmou caminho, hashes e versão informativa das DLLs carregadas. Exportação instalada V01/V02 validada: áreas/volumes de cobertura coerentes, apenas seis Qto alterados na V01 e zero na V02, geometria/GUIDs preservados. Original, fonte, cópia, DWG e template intactos; manifesto mantido na nova versão autorizada. Sessão fechada sem salvar modelo.

Testes locais finais: 139 passaram sem ignorados. CI: 137 passaram e dois testes com IFCs privados foram ignorados; ambos passaram localmente. IA Memory com 87 registros e validador pausado. Evidências: [resultado-instalacao.md](../../../sandbox/IFC-publicacao-20261224-064631/resultado-instalacao.md). A pendência de instalar a correção descrita nas seções históricas anteriores está resolvida.
