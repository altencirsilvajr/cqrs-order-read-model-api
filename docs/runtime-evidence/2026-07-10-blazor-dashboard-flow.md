# Runtime Evidence - 2026-07-10 - Blazor Dashboard Flow

## Objetivo

Validar que a dashboard local em Blazor realmente torna visivel o fluxo de CQRS e que o estado
renderizado bate com a API e com os bancos.

Rastreabilidade arquitetural:

- `ADR-0004` - Accept eventual consistency for order summary reads
- `ADR-0005` - Use a local learning dashboard for CQRS observability

## Ambiente de Execucao

API:

- `http://localhost:5242`

Dashboard:

- `http://localhost:5252`

Bancos isolados usados na evidencia:

- `output/dashboard-evidence/write-model.db`
- `output/dashboard-evidence/read-model.db`

Configuracao de runtime usada para tornar o `Pending` visivel:

- `Projection__PollIntervalMilliseconds=1000`
- `Projection__ProcessingDelayMilliseconds=4000`

Essa configuracao foi aplicada apenas na execucao da evidencia. O codigo do projeto continua com os
defaults versionados no repositório.

## Evidencia Visual

Estado inicial da dashboard:

![Dashboard initial state](images/dashboard-initial-state.png)

Estado `Pending` apos criar um pedido demo:

![Dashboard pending state](images/dashboard-pending-state.png)

Estado `Projected` apos o worker consumir a outbox:

![Dashboard projected state](images/dashboard-projected-state.png)

## Evidencia da UI em Texto

Durante a validacao automatizada no browser, a dashboard mostrou o pedido
`8b283470-f456-4f28-bdbc-b88c1a95bddb` em estado `Pending` com os seguintes sinais visiveis:

- `Pending outbox messages: 1`
- pedido recente marcado como `Pending`
- `Outbox: Pending consumption`
- `Read model: Summary not materialized yet`
- `API contract: Status Pending`
- `Lag: 166 ms`

Depois da convergencia, a mesma tela mostrou:

- `Pending outbox messages: 0`
- pedido recente marcado como `Projected`
- `Outbox: Processed at 12:01:43.782`
- `Read model: Summary materialized at version 1`
- `API contract: Status Projected`
- `Lag: 0 ms`

## Evidencia HTTP do Mesmo Fluxo

Pedido criado via API para validar o mesmo comportamento por JSON:

```json
{
  "orderId": "49bcb313-4de5-45e2-a4dc-b8c19519e133",
  "orderVersion": 1,
  "placedAtUtc": "2026-07-10T15:03:33.1440617Z"
}
```

Estado imediatamente apos a criacao:

```json
{
  "orderId": "49bcb313-4de5-45e2-a4dc-b8c19519e133",
  "projectionStatus": "Pending",
  "writeModel": {
    "orderId": "49bcb313-4de5-45e2-a4dc-b8c19519e133",
    "customerName": "Evidence Api Pending",
    "totalAmount": 301.45,
    "currency": "USD",
    "placedAtUtc": "2026-07-10T15:03:33.1440617",
    "version": 1
  },
  "outboxMessages": [
    {
      "id": "c1fc17b9-d638-4abf-bf8b-0927355f30b5",
      "eventType": "OrderPlaced",
      "aggregateVersion": 1,
      "occurredAtUtc": "2026-07-10T15:03:33.1440617",
      "processedAtUtc": null,
      "isPending": true
    }
  ],
  "readModel": null,
  "apiReadModel": {
    "projectionStatus": "Pending",
    "readModelVersion": null,
    "writeModelVersion": 1,
    "projectionLagMilliseconds": 17,
    "lastProjectedAtUtc": null,
    "lastEventOccurredAtUtc": "2026-07-10T15:03:33.1440617"
  }
}
```

Estado apos a projecao:

```json
{
  "orderId": "49bcb313-4de5-45e2-a4dc-b8c19519e133",
  "projectionStatus": "Projected",
  "writeModel": {
    "orderId": "49bcb313-4de5-45e2-a4dc-b8c19519e133",
    "customerName": "Evidence Api Pending",
    "totalAmount": 301.45,
    "currency": "USD",
    "placedAtUtc": "2026-07-10T15:03:33.1440617",
    "version": 1
  },
  "outboxMessages": [
    {
      "id": "c1fc17b9-d638-4abf-bf8b-0927355f30b5",
      "eventType": "OrderPlaced",
      "aggregateVersion": 1,
      "occurredAtUtc": "2026-07-10T15:03:33.1440617",
      "processedAtUtc": "2026-07-10T15:03:37.7873984",
      "isPending": false
    }
  ],
  "readModel": {
    "orderId": "49bcb313-4de5-45e2-a4dc-b8c19519e133",
    "customerName": "Evidence Api Pending",
    "totalAmount": 301.45,
    "currency": "USD",
    "placedAtUtc": "2026-07-10T15:03:33.1440617",
    "lastProjectedVersion": 1,
    "lastProjectedAtUtc": "2026-07-10T15:03:37.7840694"
  },
  "apiReadModel": {
    "projectionStatus": "Projected",
    "readModelVersion": 1,
    "writeModelVersion": 1,
    "projectionLagMilliseconds": 0,
    "lastProjectedAtUtc": "2026-07-10T15:03:37.7840694",
    "lastEventOccurredAtUtc": "2026-07-10T15:03:33.1440617"
  }
}
```

## Evidencia de Overview

Snapshot final do endpoint de overview:

```json
{
  "generatedAtUtc": "2026-07-10T15:02:08.1398663Z",
  "projectionWorker": {
    "enabled": true,
    "pollIntervalMilliseconds": 1000,
    "processingDelayMilliseconds": 4000
  },
  "metrics": {
    "totalOrders": 2,
    "pendingOutboxMessages": 0,
    "projectedSummaries": 2
  }
}
```

## Evidencia de Banco

Tabela `outbox_messages`:

```json
[
  {
    "AggregateId": "AB5A6039-EAB6-4BAD-B5E6-36E9808E1EED",
    "AggregateVersion": 1,
    "Type": "OrderPlaced",
    "OccurredAtUtc": "2026-07-10 15:01:19.5545041",
    "ProcessedAtUtc": "2026-07-10 15:01:24.6557622"
  },
  {
    "AggregateId": "8B283470-F456-4F28-BDBC-B88C1A95BDDB",
    "AggregateVersion": 1,
    "Type": "OrderPlaced",
    "OccurredAtUtc": "2026-07-10 15:01:39.5849977",
    "ProcessedAtUtc": "2026-07-10 15:01:43.7820643"
  }
]
```

Tabela `order_summaries`:

```json
[
  {
    "OrderId": "AB5A6039-EAB6-4BAD-B5E6-36E9808E1EED",
    "CustomerName": "Blue Harbor Labs 150119",
    "TotalAmount": "512.75",
    "Currency": "USD",
    "PlacedAtUtc": "2026-07-10 15:01:19.5545041",
    "LastProjectedVersion": 1,
    "LastProjectedAtUtc": "2026-07-10 15:01:24.629685"
  },
  {
    "OrderId": "8B283470-F456-4F28-BDBC-B88C1A95BDDB",
    "CustomerName": "Atlas Components 150139",
    "TotalAmount": "128.4",
    "Currency": "USD",
    "PlacedAtUtc": "2026-07-10 15:01:39.5849977",
    "LastProjectedVersion": 1,
    "LastProjectedAtUtc": "2026-07-10 15:01:43.7791462"
  }
]
```

## O Que Esta Evidencia Prova

1. A dashboard local sobe e consome a API corretamente.
2. O fluxo visual mostra o mesmo contrato que a API devolve.
3. O estado `Pending` fica observavel sem mascarar consistencia eventual.
4. O worker consome a outbox e faz a UI convergir para `Projected`.
5. O read model materializado e a outbox processada batem com o que a tela mostra.
