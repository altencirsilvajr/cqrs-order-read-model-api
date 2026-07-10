# 010 - Add Observability Endpoints for Learning Dashboard

## Commit

`feat: add observability endpoints for cqrs flow`

---

## Objetivo

Expor uma visao consultavel do fluxo de CQRS para que uma dashboard local consiga mostrar, em tempo
real, o caminho entre write model, outbox, worker e read model.

---

## Problema

O laboratorio ja estava tecnicamente correto, mas ainda exigia logs, SQL e leitura de codigo para
entender o que estava acontecendo depois do `POST /api/orders`.

Isso era suficiente para testes e arquitetura, mas insuficiente para aprendizado visual. Faltava uma
superficie de observabilidade que condensasse o estado do fluxo de um pedido.

---

## Solucao

Este commit adiciona:

- endpoints `/api/observability/overview` e `/api/observability/orders/{id}`;
- um reader dedicado para montar snapshots do fluxo de cada pedido;
- metadados do worker de projecao no payload de observabilidade;
- `ProcessingDelayMilliseconds` configuravel para tornar o estado `Pending` visivel em ambiente
  local de estudo;
- testes de integracao cobrindo overview e detalhe do fluxo.

---

## Rastreabilidade ADR

Novo ADR criado: `docs/adr/ADR-0005-use-a-local-learning-dashboard-for-cqrs-observability.md`.

Motivo: a nova superficie de observabilidade existe para sustentar uma dashboard local de estudo e
formaliza a decisao de manter essa UI como ferramenta pedagogica, nao como produto.

---

## Comandos Executados

```powershell
dotnet build src\CqrsOrderReadModelApi.Web\CqrsOrderReadModelApi.Web.csproj
dotnet test tests\CqrsOrderReadModelApi.IntegrationTests\CqrsOrderReadModelApi.IntegrationTests.csproj
```

---

## Explicacao Tecnica

Os novos endpoints nao substituem a API principal. Eles sintetizam informacoes que ja estavam
espalhadas em bancos diferentes:

- `OrdersWriteDbContext`;
- `OutboxMessages`;
- `OrderSummaries`;
- resultado do `IGetOrderReadModelUseCase`.

O endpoint de overview devolve uma fotografia resumida dos pedidos recentes e do estado do worker.
O endpoint de detalhe devolve o estado completo de um pedido, incluindo write model, mensagens da
outbox, read model e a mesma interpretacao de projecao que o `GET /api/orders/{id}` usa.

O `ProcessingDelayMilliseconds` nao muda a arquitetura. Ele so torna a transicao assincrona mais
observavel durante execucao local, o que melhora a capacidade de ensino do laboratorio.

---

## Conceitos Estudados

- observabilidade aplicada a CQRS;
- leitura agregada de write side e read side;
- contratos de apoio didatico;
- atraso controlado para demonstracao local.

---

## Alternativas Consideradas

### Fazer a dashboard ler SQLite diretamente

Funciona localmente, mas acopla a UI ao armazenamento e enfraquece a narrativa da API como porta de
entrada do sistema.

### Mostrar apenas logs na UI

Ajuda menos do que um snapshot estruturado do estado de cada etapa.

### Nao adicionar nenhuma superficie nova

Preservaria o backend puro, mas manteria o principal problema de compreensao do fluxo.

---

## Trade-offs

- a API ganha endpoints extras que nao sao parte do fluxo de produto;
- em troca, o laboratorio fica muito mais estudavel;
- o atraso configuravel aumenta um pouco o tempo de convergencia em desenvolvimento;
- em troca, o estado `Pending` deixa de ser um instante dificil de observar.

---

## O Que Aprendi Neste Commit

Aprendi que, em um laboratorio arquitetural, observabilidade tambem faz parte do design. Se o fluxo
nao pode ser visto com clareza, o aprendizado fica dependente demais de leitura de codigo.

---

## Proximo Passo

Usar esses endpoints para construir uma dashboard local em Blazor Server que mostre o fluxo de cada
pedido mudando visualmente de `Pending` para `Projected`.
