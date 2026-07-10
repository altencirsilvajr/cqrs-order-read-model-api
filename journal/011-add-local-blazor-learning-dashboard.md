# 011 - Add Local Blazor Learning Dashboard

## Commit

`feat: add local blazor learning dashboard`

---

## Objetivo

Criar uma UI local que transforme o fluxo de CQRS em algo visual, navegavel e observavel para quem
esta estudando o projeto.

---

## Problema

Mesmo com os endpoints de observabilidade prontos, ainda faltava uma superficie visual para ligar os
conceitos de forma imediata:

- create order;
- write model persistido;
- evento na outbox;
- worker processando;
- read model convergindo.

Sem isso, a pessoa ainda precisaria interpretar JSON cru para entender o ciclo.

---

## Solucao

Este commit adiciona um projeto novo `CqrsOrderReadModelApi.Dashboard` em Blazor Server com:

- tela unica de estudo do fluxo;
- botao `Create Demo Order`;
- polling automatico da API;
- lista de pedidos recentes;
- visualizacao em quatro etapas do pipeline;
- painel de metadados mostrando status, versoes e lag da projecao.

Tambem inclui o projeto na solution e atualiza os testes de arquitetura para aceitar o novo modulo
sem dependencias de projeto.

---

## Rastreabilidade ADR

ADR aplicado: `docs/adr/ADR-0005-use-a-local-learning-dashboard-for-cqrs-observability.md`.

Motivo: a dashboard materializa exatamente a decisao registrada no ADR de usar uma UI local como
ferramenta pedagogica, e nao como produto do laboratorio.

---

## Comandos Executados

```powershell
dotnet sln CqrsOrderReadModelApi.sln add src\CqrsOrderReadModelApi.Dashboard\CqrsOrderReadModelApi.Dashboard.csproj
dotnet build CqrsOrderReadModelApi.sln
dotnet test tests\CqrsOrderReadModelApi.ArchitectureTests\CqrsOrderReadModelApi.ArchitectureTests.csproj
```

---

## Explicacao Tecnica

O projeto da dashboard nao referencia nenhum modulo da solucao. Ele consome a API por HTTP como um
companheiro local de observabilidade.

Essa escolha preserva dois pontos:

1. o backend principal continua independente da UI;
2. a dashboard demonstra o sistema pelas mesmas superficies que outra pessoa usaria ao rodar o
   repositorio.

A pagina principal faz polling de `overview` e do pedido selecionado a cada segundo. Isso cria uma
percepcao visual de convergencia sem precisar introduzir SignalR ou streaming, o que manteria o
escopo pequeno.

---

## Conceitos Estudados

- Blazor Server como companion app local;
- polling controlado para visualizacao de consistencia eventual;
- dashboard de observabilidade focada em aprendizado;
- separacao entre API de dominio e UI de apoio.

---

## Alternativas Consideradas

### Colocar a UI dentro do projeto web principal

Diminuiria o numero de projetos, mas confundiria a historia do laboratorio e aproximaria demais a
UI de um produto.

### Fazer a dashboard ler banco diretamente

Tornaria a UI menos fiel a como o sistema se expone e mais acoplada a SQLite.

### Usar WebAssembly

Seria mais complexo do que o necessario para uma dashboard local de estudo.

---

## Trade-offs

- o repositorio ganha mais um projeto para manter;
- em troca, a compreensao do fluxo melhora muito;
- polling a cada segundo nao e a abordagem mais elegante;
- em troca, reduz bastante a complexidade e continua suficiente para um laboratorio local.

---

## O Que Aprendi Neste Commit

Aprendi que um conceito arquitetural senior fica muito mais ensinavel quando existe uma representacao
visual simples e honesta do seu fluxo real.

---

## Proximo Passo

Executar API e dashboard juntas, validar o caminho `Pending -> Projected` visualmente e registrar
evidencias reproduziveis no repositorio.
