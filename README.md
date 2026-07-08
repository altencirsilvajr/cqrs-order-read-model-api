# CQRS Order Read Model API

CQRS Order Read Model API e um laboratorio backend-only em .NET 9 para demonstrar CQRS leve,
transactional outbox, projecoes e consistencia eventual em um fluxo pequeno de pedidos.

```text
Create order -> OrderPlaced -> Outbox -> Projection worker -> OrderSummary read model
```

## Objetivo

Mostrar um backend pequeno, estudavel e tecnicamente denso que eu consiga defender em portfolio,
GitHub, LinkedIn e entrevistas Senior.

## Status Atual

Fundacao documental criada. A solution .NET 9 e o vertical funcional entram nos proximos commits.

## Processo

- commits atomicos;
- Journal por commit;
- ADR para decisao tecnica relevante;
- rastreabilidade ADR obrigatoria em todo Journal;
- processo inspirado em `C:\Users\alten\projects\dev-learning-cockpit`.

## Decisoes Que Eu Consigo Defender Em Entrevista

- `ADR-0001`: por que um laboratorio de portfolio tambem precisa de uma fonte de verdade de escopo e
  restricoes.
- `ADR-0002`: por que separar write model e read model mesmo em um sistema pequeno.
- `ADR-0003`: por que usar transactional outbox em vez de publicar evento "na mao" depois do commit.
- `ADR-0004`: por que aceitar e expor consistencia eventual em vez de mascarar o atraso do read
  model.

## Estrutura Esperada

```text
src/
tests/
docs/adr/
journal/
PROJECT_VISION.md
README.md
```

## Licenca

Ainda nao definida.
