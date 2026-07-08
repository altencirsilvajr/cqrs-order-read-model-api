# 008 - Disable Projection Worker In Integration Tests

## Commit

`test: disable projection worker in integration host`

---

## Objetivo

Eliminar corridas entre o worker de projecao em background e os testes de integracao que controlam a
projecao manualmente.

---

## Problema

Depois de fechar o vertical, a suite completa revelou um comportamento intermitente:

- o worker do host de teste ainda podia subir;
- alguns testes chamavam o processor manualmente;
- isso criava duplicidade de projecao ou mudava o estado esperado de `Pending` para `Projected`.

O problema nao estava na regra de negocio do CQRS, mas na fidelidade do ambiente de teste.

---

## Solucao

O `TestWebApplicationFactory` passou a remover explicitamente o `OrderOutboxProjectionWorker` da lista
de `IHostedService` no ambiente de teste.

Tambem continuamos forçando `Projection:EnableBackgroundWorker=false` por configuracao, mas agora a
suite nao depende apenas disso.

---

## Rastreabilidade ADR

Decisao local sem ADR novo: este commit nao muda a arquitetura do produto nem a semantica da API. Ele
apenas torna o host de teste coerente com a estrategia ja adotada de chamar o processor manualmente
em cenarios deterministas.

---

## Comandos Executados

```powershell
dotnet test CqrsOrderReadModelApi.sln
```

---

## Explicacao Tecnica

O worker de projecao existe para o runtime da aplicacao, nao para a semantica dos testes de
integracao.

Nos testes, quando eu quero provar o estado `Pending`, preciso ter certeza de que nenhuma projecao
assincrona rodou por tras. Quando eu quero provar o estado `Projected`, quero acionar o processor de
forma explicita e deterministica.

Remover o `IHostedService` do host de teste alinha a infraestrutura com essa intencao e elimina
flakiness.

---

## Conceitos Estudados

- isolamento de testes de integracao;
- remocao seletiva de `IHostedService` no host de teste;
- diferenca entre comportamento de runtime e comportamento de teste;
- hardening da suite.

---

## Alternativas Consideradas

### Confiar apenas em `Projection:EnableBackgroundWorker=false`

Melhorava o cenario, mas ainda deixava a suite dependente de configuracao para um comportamento que
precisava ser garantido de forma mais direta.

### Aumentar delays e retries nos testes

Mascararia a corrida em vez de removela.

### Remover totalmente o worker do produto

Resolveria a corrida, mas destruiria parte do valor do laboratorio.

---

## Trade-offs

- o host de teste se afasta um pouco do host de producao;
- em troca, a suite fica deterministica e mais confiavel;
- existe um pequeno custo de configuracao extra no factory;
- em troca, os testes passam a verificar exatamente o estado que pretendem verificar.

---

## O Que Aprendi Neste Commit

Aprendi que testes bons nao sao apenas testes que passam. Sao testes cujo ambiente nao disputa
controle com o proprio cenario que esta sendo validado.

---

## Proximo Passo

O vertical principal esta concluido. A proxima evolucao natural seria trocar `EnsureCreated` por
migrations e adicionar um endpoint interno para drenar a outbox em demos.
