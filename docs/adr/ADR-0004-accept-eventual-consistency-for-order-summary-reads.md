# ADR-0004 - Accept Eventual Consistency for Order Summary Reads

## Contexto

O objetivo do laboratorio e mostrar um read model alimentado assincronamente por projecao.

Quando essa arquitetura e escolhida, a leitura pode naturalmente ficar atras da escrita por algum
tempo. Tentar esconder isso levaria o sistema de volta a um fluxo sincrono ou a respostas enganosas.

## Problema

Precisamos decidir como a API deve se comportar quando:

- o pedido ja existe no write model;
- o evento ja esta na outbox;
- o read model ainda nao foi projetado ou esta atrasado.

## Alternativas

### Bloquear o comando ate a projecao terminar

Vantagem: leitura aparentemente consistente logo apos a escrita.

Desvantagem: enfraquece a separacao CQRS e mascara o custo da propagacao.

### Retornar `404` ate o read model aparecer

Vantagem: implementacao simples.

Desvantagem: esconde a existencia da escrita e perde uma informacao importante para clientes e para a
demonstracao arquitetural.

### Expor explicitamente o estado da projecao

Vantagem: clientes e avaliadores conseguem ver quando a leitura esta `Pending`, `Projected` ou
`Stale`, junto de metadados de lag.

Desvantagem: o contrato da API fica mais rico do que um CRUD trivial.

## Decisao

Aceitar consistencia eventual para leituras de `OrderSummary` e expor isso explicitamente na API.

`GET /api/orders/{id}` consulta primeiro o read model, mas tambem usa o write model para determinar
se a leitura esta pendente, projetada ou atrasada. Quando a leitura ainda nao alcancou a escrita, a
API responde `202 Accepted` com metadados de projection lag.

## Consequencias

- o read model pode evoluir de forma assincrona e honesta;
- a API passa a ensinar o cliente sobre estados de projecao, em vez de escondelos;
- o laboratorio ganha um argumento forte para entrevista sobre trade-offs de consistencia eventual.
