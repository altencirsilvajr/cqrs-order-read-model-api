# 004 - Add Order Write Model

## Commit

`feat: add order write model`

---

## Objetivo

Implementar a primeira fatia funcional do laboratorio: criar um pedido no write model por API e
persisti-lo em um banco SQLite local.

---

## Problema

Sem um write model real, CQRS continua apenas como intencao documental.

O laboratorio precisava dar seu primeiro passo de produto sem pular direto para outbox, worker e
read model. Era importante primeiro ter um comando pequeno, um agregado simples e um fluxo de
persistencia testado.

---

## Solucao

Este commit adiciona:

- agregado `Order` no dominio;
- caso de uso `PlaceOrderUseCase` na Application;
- repositorio e unit of work do write model;
- `OrdersWriteDbContext` com EF Core SQLite;
- bootstrap de persistencia no host;
- endpoint `POST /api/orders`;
- testes de dominio e integracao para o fluxo de criacao;
- `ADR-0002` para registrar a separacao entre write model e read model.

---

## Rastreabilidade ADR

Novo ADR criado: `docs/adr/ADR-0002-separate-write-model-from-read-model.md`.

Motivo: este commit deixa de tratar CQRS apenas como direcao futura e passa a estruturar o host e a
persistencia para que escrita e leitura tenham caminhos distintos. Isso afeta o desenho do
laboratorio e merece decisao arquitetural explicita.

---

## Comandos Executados

```powershell
dotnet add src/CqrsOrderReadModelApi.Infrastructure/CqrsOrderReadModelApi.Infrastructure.csproj package Microsoft.EntityFrameworkCore --version 9.0.8
dotnet add src/CqrsOrderReadModelApi.Infrastructure/CqrsOrderReadModelApi.Infrastructure.csproj package Microsoft.EntityFrameworkCore.Sqlite --version 9.0.8
dotnet add src/CqrsOrderReadModelApi.Infrastructure/CqrsOrderReadModelApi.Infrastructure.csproj package Microsoft.Extensions.DependencyInjection.Abstractions --version 9.0.8
dotnet add src/CqrsOrderReadModelApi.Infrastructure/CqrsOrderReadModelApi.Infrastructure.csproj package Microsoft.Extensions.Hosting.Abstractions --version 9.0.8
dotnet add src/CqrsOrderReadModelApi.Infrastructure/CqrsOrderReadModelApi.Infrastructure.csproj package Microsoft.Extensions.Options.ConfigurationExtensions --version 9.0.8
dotnet add tests/CqrsOrderReadModelApi.IntegrationTests/CqrsOrderReadModelApi.IntegrationTests.csproj package Microsoft.AspNetCore.Mvc.Testing --version 9.0.8
dotnet test CqrsOrderReadModelApi.sln
```

---

## Explicacao Tecnica

O coracao deste commit e pequeno de proposito.

`Order` guarda apenas os dados necessarios para o laboratorio e aplica invariantes simples:

- nome do cliente obrigatorio;
- valor total positivo;
- moeda normalizada para ISO de tres letras;
- valor arredondado para duas casas.

Isso evita cair cedo demais em um dominio inflado. O foco aqui nao e modelar um e-commerce inteiro,
mas criar um agregado suficiente para suportar a trilha CQRS.

Na Application, o `PlaceOrderUseCase` depende de tres coisas:

- um relogio para controlar `PlacedAtUtc`;
- um repositorio de escrita;
- um unit of work para persistir a transacao.

Essa combinacao deixa o fluxo de comando pequeno e legivel. O caso de uso cria o agregado, persiste e
retorna um resultado orientado ao endpoint.

Na Infrastructure, o write model entra por `OrdersWriteDbContext`. O host garante `EnsureCreated`
para manter o laboratorio pequeno e reproduzivel sem desviar o foco para migrations nesta fase.

Tambem foi introduzido `PersistenceOptions` com caminhos separados para write e read model. Mesmo sem
usar o read model ainda, esse detalhe ajuda a concretizar a direcao do ADR-0002.

---

## Conceitos Estudados

- agregado pequeno e coerente;
- command use case;
- repositorio de escrita;
- unit of work;
- EF Core SQLite;
- teste de integracao com `WebApplicationFactory`;
- separacao intencional entre host e logica de aplicacao.

---

## Alternativas Consideradas

### Escrever direto no `Program.cs`

Seria mais rapido, mas reduziria muito a qualidade pedagogica do laboratorio.

### Criar o read model antes do write model

Isso inverteria a pressao natural do fluxo. Primeiro o pedido precisa nascer; depois ele pode ser
projetado.

### Introduzir migrations agora

Seria possivel, mas desviaria o foco cedo demais para infraestrutura operacional. Neste momento,
`EnsureCreated` ajuda a manter o laboratorio pequeno.

---

## Trade-offs

- usar EF Core com SQLite aumenta um pouco o bootstrap comparado a persistencia em memoria;
- em troca, cria uma trilha mais convincente para portfolio e testes de integracao;
- adiar migrations simplifica a fase atual;
- em troca, essa decisao precisara ser explicada como escolha de laboratorio, nao de producao.

---

## O Que Aprendi Neste Commit

Aprendi que o primeiro slice funcional precisa ser estreito o bastante para continuar ensinavel.

Ao resistir a tentacao de implementar outbox e read model ao mesmo tempo, o historico fica mais
legivel e cada commit consegue contar uma ideia central.

---

## Proximo Passo

Registrar o evento `OrderPlaced` e persisti-lo em uma transactional outbox no mesmo commit da
escrita, preparando a projecao assincrona do read model.
