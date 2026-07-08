# CQRS Order Read Model API

CQRS Order Read Model API e um laboratorio backend-only em .NET 9 para demonstrar CQRS leve,
transactional outbox, projecoes e consistencia eventual em um fluxo pequeno de pedidos.

```text
POST /api/orders
  -> write model persists Order
  -> OrderPlaced enters transactional outbox
  -> background worker projects OrderSummary
GET /api/orders/{id}
  -> reads OrderSummary
  -> exposes projection lag when read model is behind
```

## Objetivo

Mostrar um backend pequeno, estudavel e tecnicamente denso que eu consiga defender em portfolio,
GitHub, LinkedIn e entrevistas Senior.

## Status Atual

Vertical funcional concluido:

- cria pedido no write model;
- registra `OrderPlaced`;
- persiste evento em transactional outbox;
- projeta `OrderSummary` em banco de leitura separado;
- consulta pedido pelo read model;
- expone `Pending`, `Projected` e `Stale` como estados de projecao.

## Stack

- .NET 9 / `net9.0`
- ASP.NET Core Minimal APIs
- EF Core + SQLite
- worker `BackgroundService`
- xUnit + `WebApplicationFactory`

## Como Rodar

```powershell
dotnet run --project .\src\CqrsOrderReadModelApi.Web\CqrsOrderReadModelApi.Web.csproj
```

Endpoints principais:

- `POST /api/orders`
- `GET /api/orders/{id}`

## Testes

```powershell
dotnet test .\CqrsOrderReadModelApi.sln
```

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
- `ADR-0003`: por que usar transactional outbox em vez de publicar evento depois do commit.
- `ADR-0004`: por que aceitar e expor consistencia eventual em vez de mascarar o atraso do read
  model.
- `EnsureCreated` em vez de migrations nesta fase:
  decisao local para manter o laboratorio focado em CQRS; em producao eu migraria para migrations.
- processor testavel separado do worker:
  o scheduler fica fino e a regra de projecao continua deterministica na suite.

## Estrutura

```text
src/
  CqrsOrderReadModelApi.Domain/
  CqrsOrderReadModelApi.Application/
  CqrsOrderReadModelApi.Infrastructure/
  CqrsOrderReadModelApi.Web/
tests/
  CqrsOrderReadModelApi.DomainTests/
  CqrsOrderReadModelApi.IntegrationTests/
  CqrsOrderReadModelApi.ArchitectureTests/
docs/adr/
journal/
PROJECT_VISION.md
README.md
```

## Licenca

Ainda nao definida.
