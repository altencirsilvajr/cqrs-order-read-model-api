# 009 - Verify Background Projection Worker

## Commit

`test: verify background projection worker`

---

## Objetivo

Provar com teste de integracao que o `BackgroundService` real do projeto consegue projetar o read
model sem ajuda manual do processor.

---

## Problema

O vertical principal ja estava funcional, mas a evidencia automatizada mais forte ainda cobria
principalmente o processor chamado de forma explicita.

Isso deixava uma zona cinzenta: o desenho do worker estava correto, mas faltava uma prova executavel
de que o host real, com o worker ligado, processa a outbox e faz o `GET /api/orders/{id}` convergir
para `Projected`.

---

## Solucao

Este commit faz duas coisas:

- refatora o `TestWebApplicationFactory` para suportar modos com worker ligado ou desligado;
- adiciona `BackgroundProjectionWorkerTests`, que sobe o host com worker habilitado, cria um pedido e
  faz polling da API ate observar a projecao automatica do summary.

Tambem mantem o factory padrao em modo deterministico para os testes que validam `Pending` e
projecao manual.

---

## Rastreabilidade ADR

ADR aplicado: `docs/adr/ADR-0004-accept-eventual-consistency-for-order-summary-reads.md`.

Motivo: este commit fortalece a evidencia de runtime para a decisao ja tomada de aceitar consistencia
eventual e depender de um worker em background para fazer a leitura convergir.

---

## Comandos Executados

```powershell
dotnet test CqrsOrderReadModelApi.sln
```

---

## Explicacao Tecnica

O host de testes agora tem duas personalidades intencionais:

- `TestWebApplicationFactory`: desliga e remove o worker para cenarios deterministas;
- `WorkerEnabledWebApplicationFactory`: liga o worker e acelera o polling para validar convergencia.

Essa separacao melhora a qualidade da suite por dois motivos:

1. preserva testes precisos para estados como `Pending`;
2. adiciona uma prova real de comportamento assincrono do host.

O novo teste nao chama `IOrderOutboxProjectionProcessor` diretamente. Ele faz apenas:

- `POST /api/orders`;
- polling de `GET /api/orders/{id}`;
- espera ate o contrato mudar para `Projected`.

Isso torna a evidencia mais aderente ao requisito de produto: o worker real projeta o summary.

---

## Conceitos Estudados

- teste de integracao de `BackgroundService`;
- polling controlado em cenarios assincronos;
- factories especializadas por intencao de teste;
- convergencia observavel de read model.

---

## Alternativas Consideradas

### Considerar suficiente o teste do processor manual

Boa cobertura de regra, mas cobertura incompleta do runtime real do host.

### Rodar apenas smoke manual fora da suite

Geraria evidencia fragil e nao versionada.

### Ligar o worker em todos os testes

Reintroduziria corrida e perda de determinismo nos testes que precisam observar `Pending`.

---

## Trade-offs

- a suite ganha um teste com polling e pode ficar um pouco mais lenta;
- em troca, a prova do requisito do worker fica bem mais forte;
- manter dois factories aumenta o numero de tipos de teste;
- em troca, cada conjunto de cenarios ganha um ambiente coerente com sua intencao.

---

## O Que Aprendi Neste Commit

Aprendi que uma boa arquitetura assincrona precisa de dois tipos diferentes de evidencia:

- evidencia deterministica da regra interna;
- evidencia de que o runtime real converge do jeito esperado.

Ter os dois deixa o projeto mais defendivel.

---

## Proximo Passo

Com esse teste, o escopo original do Projeto 2 fica essencialmente fechado. Se eu continuar depois
disso, os proximos passos ja entram em evolucoes fora do vertical principal, como migrations,
operacao da outbox e refinamentos de portfolio.
