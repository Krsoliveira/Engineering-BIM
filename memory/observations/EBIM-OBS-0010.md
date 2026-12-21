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

## Revisão

Planejamento documental em 21/12/2026. A aplicação a cada projeto permanece sujeita à definição das cotas e à aprovação específica.

- [Diretrizes de visualização](../../documentation/Visualizacao-3D.md)
- [Roadmap](../../documentation/ROADMAP.md)
