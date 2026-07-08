# 002 - Create Dotnet Solution

## Commit

`build: create dotnet solution`

---

## Objetivo

Criar a espinha dorsal tecnica do laboratorio em .NET 9, com projetos separados por responsabilidade
e referencias coerentes com a direcao de dependencias desejada.

---

## Problema

Sem uma solution base, os proximos commits de dominio, outbox e projecao ficariam misturados com
bootstrap de infraestrutura.

Isso poluiria o historico e dificultaria o estudo do que realmente pertence a CQRS e do que era
apenas criacao de projeto.

---

## Solucao

Foi criada uma solution `CqrsOrderReadModelApi.sln` com os seguintes projetos:

- `src/CqrsOrderReadModelApi.Domain`
- `src/CqrsOrderReadModelApi.Application`
- `src/CqrsOrderReadModelApi.Infrastructure`
- `src/CqrsOrderReadModelApi.Web`
- `tests/CqrsOrderReadModelApi.DomainTests`
- `tests/CqrsOrderReadModelApi.IntegrationTests`
- `tests/CqrsOrderReadModelApi.ArchitectureTests`

Tambem foi adicionado `global.json` para fixar o SDK `9.0.315` e foi gerado `.gitignore` padrao do
ecossistema .NET.

As referencias entre projetos foram deixadas intencionais desde o inicio:

- `Application -> Domain`
- `Infrastructure -> Application`
- `Web -> Application + Infrastructure`

---

## Rastreabilidade ADR

Decisao local sem ADR novo: a criacao da solution e a separacao inicial em projetos implementam a
visao ja registrada em `PROJECT_VISION.md`, mas ainda nao introduzem uma nova decisao arquitetural
relevante alem das ADRs esperadas para write/read split, outbox e consistencia eventual.

---

## Comandos Executados

```powershell
New-Item -ItemType Directory -Path C:\Users\alten\projects\cqrs-order-read-model-api\src,C:\Users\alten\projects\cqrs-order-read-model-api\tests
dotnet new sln -n CqrsOrderReadModelApi
dotnet new gitignore
dotnet new classlib -n CqrsOrderReadModelApi.Domain -f net9.0 -o src/CqrsOrderReadModelApi.Domain
dotnet new classlib -n CqrsOrderReadModelApi.Application -f net9.0 -o src/CqrsOrderReadModelApi.Application
dotnet new classlib -n CqrsOrderReadModelApi.Infrastructure -f net9.0 -o src/CqrsOrderReadModelApi.Infrastructure
dotnet new web -n CqrsOrderReadModelApi.Web -f net9.0 -o src/CqrsOrderReadModelApi.Web
dotnet new xunit -n CqrsOrderReadModelApi.DomainTests -f net9.0 -o tests/CqrsOrderReadModelApi.DomainTests
dotnet new xunit -n CqrsOrderReadModelApi.IntegrationTests -f net9.0 -o tests/CqrsOrderReadModelApi.IntegrationTests
dotnet new xunit -n CqrsOrderReadModelApi.ArchitectureTests -f net9.0 -o tests/CqrsOrderReadModelApi.ArchitectureTests
dotnet sln CqrsOrderReadModelApi.sln add src/CqrsOrderReadModelApi.Domain/CqrsOrderReadModelApi.Domain.csproj src/CqrsOrderReadModelApi.Application/CqrsOrderReadModelApi.Application.csproj src/CqrsOrderReadModelApi.Infrastructure/CqrsOrderReadModelApi.Infrastructure.csproj src/CqrsOrderReadModelApi.Web/CqrsOrderReadModelApi.Web.csproj tests/CqrsOrderReadModelApi.DomainTests/CqrsOrderReadModelApi.DomainTests.csproj tests/CqrsOrderReadModelApi.IntegrationTests/CqrsOrderReadModelApi.IntegrationTests.csproj tests/CqrsOrderReadModelApi.ArchitectureTests/CqrsOrderReadModelApi.ArchitectureTests.csproj
dotnet add src/CqrsOrderReadModelApi.Application/CqrsOrderReadModelApi.Application.csproj reference src/CqrsOrderReadModelApi.Domain/CqrsOrderReadModelApi.Domain.csproj
dotnet add src/CqrsOrderReadModelApi.Infrastructure/CqrsOrderReadModelApi.Infrastructure.csproj reference src/CqrsOrderReadModelApi.Application/CqrsOrderReadModelApi.Application.csproj
dotnet add src/CqrsOrderReadModelApi.Web/CqrsOrderReadModelApi.Web.csproj reference src/CqrsOrderReadModelApi.Application/CqrsOrderReadModelApi.Application.csproj src/CqrsOrderReadModelApi.Infrastructure/CqrsOrderReadModelApi.Infrastructure.csproj
dotnet add tests/CqrsOrderReadModelApi.DomainTests/CqrsOrderReadModelApi.DomainTests.csproj reference src/CqrsOrderReadModelApi.Domain/CqrsOrderReadModelApi.Domain.csproj
dotnet add tests/CqrsOrderReadModelApi.IntegrationTests/CqrsOrderReadModelApi.IntegrationTests.csproj reference src/CqrsOrderReadModelApi.Web/CqrsOrderReadModelApi.Web.csproj
Remove-Item -LiteralPath C:\Users\alten\projects\cqrs-order-read-model-api\src\CqrsOrderReadModelApi.Domain\Class1.cs,C:\Users\alten\projects\cqrs-order-read-model-api\src\CqrsOrderReadModelApi.Application\Class1.cs,C:\Users\alten\projects\cqrs-order-read-model-api\src\CqrsOrderReadModelApi.Infrastructure\Class1.cs,C:\Users\alten\projects\cqrs-order-read-model-api\tests\CqrsOrderReadModelApi.DomainTests\UnitTest1.cs,C:\Users\alten\projects\cqrs-order-read-model-api\tests\CqrsOrderReadModelApi.IntegrationTests\UnitTest1.cs,C:\Users\alten\projects\cqrs-order-read-model-api\tests\CqrsOrderReadModelApi.ArchitectureTests\UnitTest1.cs
```

---

## Explicacao Tecnica

Este commit escolhe uma arquitetura simples, mas nao monolitica em um unico projeto.

Mesmo para um laboratorio pequeno, separar `Domain`, `Application`, `Infrastructure` e `Web` traz
dois ganhos pedagogicos importantes:

1. fica mais facil demonstrar direcao de dependencias;
2. fica mais facil mostrar onde CQRS e detalhe de aplicacao e onde persistencia e detalhe de
   infraestrutura.

Ao mesmo tempo, a solution nao foi inflada com projetos demais. Ha poucos projetos e cada um possui
uma responsabilidade defensavel em entrevista.

O `global.json` tambem importa. Em um repositorio de portfolio, "funciona na minha maquina" nao e um
argumento forte. Fixar o SDK reduz variabilidade no bootstrap e torna o ambiente mais reprodutivel.

---

## Conceitos Estudados

- bootstrap de solution .NET 9;
- direcao de dependencias;
- estrutura basica de Clean Architecture simplificada;
- controle de versao do SDK;
- separacao entre codigo de produto e codigo de teste.

---

## Alternativas Consideradas

### Um unico projeto web

Seria o caminho mais rapido, mas reduziria o valor pedagogico do laboratorio e tornaria write model,
read model e projecoes mais dificeis de isolar.

### Mais projetos desde o inicio

Seria possivel criar `ApplicationTests`, `InfrastructureTests` e outros projetos vazios, mas isso
aumentaria cerimonia cedo demais para um laboratorio pequeno.

### Nao fixar o SDK com `global.json`

Funcionaria enquanto a maquina local continuasse estavel, mas deixaria o repositorio mais fraco em
reprodutibilidade.

---

## Trade-offs

- separar projetos cedo aumenta o bootstrap inicial;
- em troca, melhora a legibilidade das proximas decisoes;
- manter poucos projetos reduz cerimonia;
- em troca, alguns testes de aplicacao e infraestrutura podem coexistir no mesmo projeto de
  integracao enquanto o laboratorio ainda e pequeno.

---

## O Que Aprendi Neste Commit

Aprendi que "pequeno" nao significa "sem arquitetura". Significa ter a menor arquitetura que ainda
deixa os trade-offs visiveis.

Neste caso, a separacao em poucos projetos ja cria um mapa claro para os proximos commits sem
transformar o laboratorio em um framework de si mesmo.

---

## Proximo Passo

Adicionar guardrails automatizados para o repositorio, especialmente:

- teste da direcao aprovada de dependencias entre projetos;
- teste que exige rastreabilidade ADR em todos os Journals.
