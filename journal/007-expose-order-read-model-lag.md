# 007 - Expose Order Read Model Lag

## Commit

`feat: expose order read model lag`

---

## Objetivo

Fechar o vertical do laboratorio expondo o pedido pelo read model e sinalizando quando a leitura ainda
nao alcancou a escrita.

---

## Problema

Depois da projecao, o laboratorio ja possuia CQRS internamente, mas ainda faltava a parte mais
importante para entrevista: tornar a consistencia eventual visivel no contrato HTTP.

Sem isso, a API pareceria apenas um CRUD com worker nos bastidores.

---

## Solucao

Este commit adiciona:

- query use case `GetOrderReadModelUseCase`;
- readers de summary e status de projecao;
- endpoint `GET /api/orders/{id}`;
- resposta com `ProjectionStatus`, versoes e `ProjectionLagMilliseconds`;
- `202 Accepted` quando o read model ainda nao alcancou a escrita;
- testes de integracao para estados `Pending` e `Projected`;
- `ADR-0004` para registrar a aceitacao explicita de consistencia eventual;
- atualizacao do README para refletir o vertical concluido.

---

## Rastreabilidade ADR

Novo ADR criado: `docs/adr/ADR-0004-accept-eventual-consistency-for-order-summary-reads.md`.

Motivo: a forma de responder a consultas enquanto a projecao esta atrasada e uma decisao de produto e
arquitetura. Ela afeta semantica HTTP, experiencia do cliente e a honestidade do laboratorio sobre
consistencia eventual.

---

## Comandos Executados

```powershell
dotnet test CqrsOrderReadModelApi.sln
```

---

## Explicacao Tecnica

O endpoint `GET /api/orders/{id}` usa o read model como fonte principal, mas cruza essa informacao
com o estado do write model.

Essa combinacao permite distinguir quatro cenarios:

- `NotFound`: nem write model nem read model conhecem o pedido;
- `Pending`: o pedido existe na escrita, mas o summary ainda nao apareceu na leitura;
- `Projected`: a leitura ja esta alinhada com a escrita;
- `Stale`: existe summary, mas ha indicio de que a escrita avancou alem da ultima projecao.

Para tornar isso ensinavel, a resposta inclui `ProjectionLagMilliseconds`.

Essa metrica nao transforma o sistema em "fortemente consistente". Ela apenas torna visivel a
distancia temporal entre o ultimo evento da escrita e o momento atual do processamento.

O resultado e uma API que nao esconde seus trade-offs. Esse e exatamente o tipo de honestidade que eu
quero conseguir defender em entrevista.

---

## Conceitos Estudados

- consistencia eventual;
- semantica HTTP para leitura atrasada;
- query use case;
- combinacao de read model com metadados do write model;
- contrato de API orientado a estados de projecao.

---

## Alternativas Consideradas

### Retornar `404` enquanto o summary nao existe

Implementacao simples, mas enganosa sobre o estado real da escrita.

### Forcar escrita a esperar a projecao

Reduziria o interesse arquitetural do laboratorio e esconderia a latencia natural do read model.

### Expor apenas um booleano `isProjected`

Melhor do que nada, mas muito mais pobre do que estados explicitos com versao e lag.

---

## Trade-offs

- o contrato da API fica mais rico do que um CRUD trivial;
- em troca, ele comunica melhor o comportamento real do sistema;
- consultar write e read para montar o status custa um pouco mais;
- em troca, a API ganha poder diagnostico e valor didatico.

---

## O Que Aprendi Neste Commit

Aprendi que consistencia eventual fica muito mais convincente quando deixa de ser um slide e vira um
contrato observavel.

Ao devolver `202 Accepted` com metadados de lag, o projeto passa a mostrar nao apenas que usa CQRS,
mas que sabe conversar honestamente sobre seus efeitos.

---

## Proximo Passo

Se eu continuar este projeto depois deste vertical, os proximos incrementos mais naturais seriam:

- adicionar um endpoint interno para drenar a outbox sob demanda em demos;
- trocar `EnsureCreated` por migrations;
- enriquecer o summary com mais eventos sem perder idempotencia.
