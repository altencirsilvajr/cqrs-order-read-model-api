# 006 - Project Order Summary Read Model

## Commit

`feat: project order summary read model`

---

## Objetivo

Criar o lado de leitura separado do laboratorio e projetar `OrderSummary` a partir da outbox.

---

## Problema

Depois de salvar pedido e evento, o projeto ainda nao demonstrava CQRS de verdade.

Faltava uma leitura separada, alimentada assincronamente, para provar que o write model nao precisa
servir consultas diretamente.

---

## Solucao

Este commit adiciona:

- `OrdersReadDbContext` com banco SQLite separado;
- entidade `OrderSummaryReadModel`;
- `OrderOutboxProjectionProcessor` idempotente;
- `OrderOutboxProjectionWorker` em background;
- configuracao de projection batch e poll interval;
- inicializacao do banco de leitura no host;
- teste de integracao que projeta uma mensagem pendente para o read model.

---

## Rastreabilidade ADR

ADR aplicado: `docs/adr/ADR-0002-separate-write-model-from-read-model.md`.

Motivo: este commit implementa materialmente a separacao ja decidida entre escrita e leitura. O
projetor e o banco de leitura dedicado sao a concretizacao do split defendido no ADR-0002.

---

## Comandos Executados

```powershell
dotnet test CqrsOrderReadModelApi.sln
```

---

## Explicacao Tecnica

O read model nasce em um `OrdersReadDbContext` separado do write model.

Isso nao e apenas uma organizacao de pastas. O laboratorio passa a ter dois bancos SQLite diferentes:

- um para pedidos e outbox;
- outro para `OrderSummary`.

`OrderOutboxProjectionProcessor` le mensagens pendentes em ordem de `OccurredAtUtc`, desserializa o
evento `OrderPlaced` e aplica um upsert no read model.

A idempotencia basica aparece em `LastProjectedVersion`. Se a mensagem for reprocessada porque o
write model ainda nao conseguiu marcar `ProcessedAtUtc`, o resumo nao regride nem duplica estado.

O worker em background e deliberadamente fino. Ele so cria scope, resolve o processor e roda o lote.
Toda a decisao interessante fica no processor, que tambem pode ser chamado diretamente pelos testes.

---

## Conceitos Estudados

- read model separado;
- projecao assincrona;
- processor idempotente;
- `BackgroundService`;
- leitura de outbox em lote;
- separacao entre scheduler e regra de projecao.

---

## Alternativas Consideradas

### Projetar no mesmo banco da escrita

Seria mais simples, mas enfraqueceria a clareza do split CQRS.

### Fazer o endpoint de escrita atualizar o read model diretamente

Isso esconderia a consistencia eventual em vez de demonstra-la.

### Testar apenas o worker com polling real

Seria possivel, mas deixaria a suite mais lenta e menos deterministica. O worker fino permite testar
o processor diretamente.

---

## Trade-offs

- dois bancos aumentam a quantidade de moving parts;
- em troca, a separacao entre write e read fica muito mais concreta;
- processar e salvar mensagem por mensagem reduz throughput teorico;
- em troca, simplifica a historia de falha e reprocessamento para um laboratorio pequeno.

---

## O Que Aprendi Neste Commit

Aprendi que a projecao so fica realmente ensinavel quando o scheduler e a regra de negocio nao ficam
misturados.

Separar worker e processor deixou mais claro onde esta a infraestrutura de tempo e onde esta a logica
de transformar eventos em leitura.

---

## Proximo Passo

Expor a consulta do pedido pelo read model e sinalizar quando a leitura ainda nao alcancou a escrita.
