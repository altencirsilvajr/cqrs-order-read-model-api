# 005 - Add Order Placed Transactional Outbox

## Commit

`feat: add order placed transactional outbox`

---

## Objetivo

Garantir que o evento `OrderPlaced` seja persistido junto com o pedido no write model.

---

## Problema

Sem outbox transacional, o laboratorio ficaria fraco exatamente no ponto em que deveria ser mais
interessante.

Salvar o pedido primeiro e tentar "publicar" o evento depois criaria uma janela de falha que
contradiz o valor pedagogico do projeto. O read model futuro poderia simplesmente perder eventos.

---

## Solucao

Este commit adiciona:

- evento de dominio `OrderPlaced`;
- porta `IOrderEventOutbox` na Application;
- entidade `OutboxMessage` na Infrastructure;
- persistencia da outbox no mesmo `OrdersWriteDbContext`;
- serializacao do evento para payload JSON;
- teste de integracao que comprova a presenca da mensagem pendente apos `POST /api/orders`;
- `ADR-0003` registrando a decisao de usar transactional outbox.

---

## Rastreabilidade ADR

Novo ADR criado: `docs/adr/ADR-0003-use-transactional-outbox-for-order-events.md`.

Motivo: a forma de registrar eventos de pedido afeta confiabilidade, fluxo de projecao e toda a
evolucao do laboratorio para eventual consistency. Isso e uma decisao arquitetural relevante.

---

## Comandos Executados

```powershell
dotnet test CqrsOrderReadModelApi.sln
```

---

## Explicacao Tecnica

O `PlaceOrderUseCase` agora cria um `OrderPlaced` a partir do agregado e entrega esse evento para a
porta `IOrderEventOutbox`.

Na Infrastructure, `EfCoreOrderEventOutbox` traduz o evento para uma entidade `OutboxMessage`. O
payload fica serializado em JSON e o registro guarda:

- `AggregateId`;
- `AggregateVersion`;
- `Type`;
- `OccurredAtUtc`;
- `ProcessedAtUtc`;
- `Payload`.

Como a outbox vive no mesmo `OrdersWriteDbContext`, o `SaveChangesAsync` persiste pedido e evento no
mesmo boundary transacional do SQLite.

Isso ainda nao projeta o read model. Mas cria a garantia local de que o read model futuro nunca
dependera de um evento volatil publicado "na sorte" depois do commit.

---

## Conceitos Estudados

- transactional outbox;
- confiabilidade de eventos;
- serializacao de payload;
- persistencia atomica no write model;
- preparacao para projecao assincrona.

---

## Alternativas Consideradas

### Publicar evento por codigo apos salvar

Simples demais e fragil demais para o objetivo do laboratorio.

### Persistir apenas um flag no pedido

Nao daria ao worker futuro uma fila explicita e ordenavel de mensagens pendentes.

### Introduzir broker externo agora

Aumentaria demais o escopo do laboratorio. A outbox local atende melhor ao objetivo de estudo.

---

## Trade-offs

- a tabela de outbox aumenta a infraestrutura do write model;
- em troca, melhora muito a historia arquitetural do repositorio;
- o payload JSON adiciona serializacao e desserializacao;
- em troca, prepara um boundary claro entre escrita e projecao.

---

## O Que Aprendi Neste Commit

Aprendi que o valor da outbox nao esta em "ter mais uma tabela". Ele esta em transformar perda de
evento em backlog observavel.

Esse tipo de trade-off costuma aparecer em entrevistas Senior, e agora o repositorio passa a ter um
exemplo concreto para sustentar a conversa.

---

## Proximo Passo

Criar o read model separado e um worker que consuma a outbox para projetar `OrderSummary`.
