# Observação | Planejar níveis por pavimento em cada projeto

## Metadados para o índice

```json
{
  "id": "EBIM-OBS-0010",
  "type": "observation",
  "path": "observations/EBIM-OBS-0010.md",
  "status": "DRAFT",
  "title": "Planejar níveis por pavimento em cada projeto",
  "stage": "Planejamento de níveis dos projetos",
  "category": "modelagem BIM",
  "context": "Proposta de organização de níveis no Revit, sem edição de modelos",
  "createdOn": "2026-12-21",
  "updatedOn": "2026-12-21",
  "validity": "DRAFT",
  "tags": [
    "revit",
    "niveis",
    "pavimentos",
    "cortes"
  ],
  "evidence": [
    "../documentation/Visualizacao-3D.md",
    "../documentation/ROADMAP.md"
  ],
  "relatedDecisions": [],
  "relatedRecords": [],
  "relatedErrors": [],
  "relatedLessons": [],
  "relatedRegressions": []
}
```

## Fato observado

O usuário solicitou incluir nas próximas etapas a configuração de níveis dos projetos. Propôs Nível 1 para o térreo e Nível 2 para o pavimento seguinte. A proposta visa organizar cortes e visualização 3D.

## Investigação

O Revit utiliza níveis como referências horizontais para elementos associados. A nomenclatura e as cotas precisam ser confirmadas por projeto. Um nível de referência pode dispensar planta associada. Antes de alterar níveis existentes, inventariar elementos condicionados e vistas relacionadas. Movimentar um nível pode afetar esses elementos.

O diagnóstico futuro deve comparar as cotas aprovadas com os níveis existentes e propor mudanças para aprovação. A validação deve conferir cortes, elevações e caixas de corte das vistas 3D quando aplicável. Nenhuma alteração de RVT foi executada nesta etapa.

## Continuidade em 21/12/2026

O inventário foi integrado pelo PR 20. A prévia foi integrada pelo PR 36 e validada no Revit 2026.5 em cópia descartável do RES-001, com reutilização de nível, dois pavimentos simulados e conflito de cota. O exemplo de 3000 mm não define cota de projeto. A criação permanece na issue 17. As issues 21 a 35 organizam as etapas de arquitetura e engenharia no roadmap.

## Perfil reutilizável em validação

A issue 21 introduz leitura e validação de perfil JSON por projeto em modo somente leitura. O cenário de obra nova usa o térreo a 0 mm e o pavimento superior a 3.000 mm com estado provisório. No Revit 2026.5, a cópia de teste exibiu zero erros e três avisos, incluindo a cota provisória e os campos de identificação e revisão ausentes. O RVT foi fechado sem salvar e os hashes do modelo e manifesto conferidos.

O perfil é selecionado como arquivo e não fica automaticamente vinculado ao RVT. Em 22/12/2026, o comando também foi validado em uma cópia do RES-001 com perfil de ampliação R01. O diálogo apresentou zero erros e um aviso para a cota simulada de 3.000 mm como provisória. A cópia foi fechada sem salvar, com hashes da origem e do manifesto conferidos. A execução permaneceu limitada à consulta do arquivo JSON.

## Consulta municipal em validação

A issue 22 introduz um perfil JSON externo para registrar localidade, zona, revisão, fonte, dispositivo, valores, unidades e datas informadas. A consulta destaca lacunas e solicita conferência humana de fonte, vigência e aplicabilidade. Nenhuma regra real foi adotada nesta etapa. A consulta não verifica o conteúdo das fontes nem identifica automaticamente quais regras são necessárias.

Em 22/12/2026, o comando foi validado no Revit 2026.5 usando uma cópia do modelo de obra nova e um perfil fictício incompleto. A interface apresentou seis avisos. A cópia foi fechada sem salvar e os hashes da origem e do manifesto conferiram. A validação de uma localidade real permanece pendente.

## Revisão

Planejamento documental em 21/12/2026. A aplicação a cada projeto permanece sujeita à definição das cotas e à aprovação específica.

- [Diretrizes de visualização](../../documentation/Visualizacao-3D.md)
- [Roadmap](../../documentation/ROADMAP.md)
