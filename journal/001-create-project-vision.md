# 001 - Create Project Vision

## Commit

`docs: create project vision`

---

## Objetivo

Criar a fundacao documental do laboratorio antes da primeira linha de codigo da solution .NET 9.

Este commit estabelece a visao do projeto, o README inicial e a primeira decisao arquitetural que
governa o restante do historico.

---

## Problema

Um laboratorio de portfolio pode facilmente cair em dois extremos:

- virar um CRUD sem densidade arquitetural;
- crescer demais e perder estudabilidade.

Sem uma fonte de verdade explicita para escopo, restricoes e intencao, os proximos commits poderiam
ate ficar tecnicamente corretos, mas ainda assim desalinhar o projeto do objetivo principal: ser um
laboratorio pequeno e defendivel sobre CQRS leve, outbox e consistencia eventual.

---

## Solucao

Foram criados quatro artefatos iniciais:

- `PROJECT_VISION.md` como fonte de verdade estrategica;
- `README.md` como ponto de entrada do repositorio;
- `docs/adr/ADR-0001-project-vision-as-source-of-truth.md` para registrar a decisao;
- `journal/001-create-project-vision.md` para explicar este commit.

Tambem foi inicializado um repositorio Git com branch principal `main`.

---

## Rastreabilidade ADR

Novo ADR criado: `docs/adr/ADR-0001-project-vision-as-source-of-truth.md`.

Motivo: este commit introduz uma decisao estrutural nova sobre governanca do projeto. A escolha de
ter um `PROJECT_VISION.md` como fonte de verdade nao e apenas editorial; ela direciona escopo,
roadmap, documentacao e criterio para aceitar ou rejeitar crescimento futuro do laboratorio.

---

## Comandos Executados

```powershell
Get-ChildItem -Name C:\Users\alten\projects
Get-ChildItem -Name C:\Users\alten\projects\dev-learning-cockpit
rg --files C:\Users\alten\projects\dev-learning-cockpit
Get-Content -Raw C:\Users\alten\.codex\skills\aspnet-core\SKILL.md
Get-Content -Raw C:\Users\alten\.codex\skills\aspnet-core\references\stack-selection.md
Get-Content -Raw C:\Users\alten\.codex\skills\aspnet-core\references\program-and-pipeline.md
Get-Content -Raw C:\Users\alten\.codex\skills\aspnet-core\references\apis-minimal-and-controllers.md
Get-Content -Raw C:\Users\alten\.codex\skills\aspnet-core\references\realtime-grpc-and-background-work.md
Get-Content -Raw C:\Users\alten\.codex\skills\aspnet-core\references\testing-performance-and-operations.md
Get-Content -Raw C:\Users\alten\projects\dev-learning-cockpit\PROJECT_VISION.md
Get-Content -Raw C:\Users\alten\projects\dev-learning-cockpit\README.md
Get-Content -Raw C:\Users\alten\projects\dev-learning-cockpit\tests\DevLearningCockpit.ArchitectureTests\JournalGovernanceTests.cs
Get-Content -Raw C:\Users\alten\projects\dev-learning-cockpit\docs\adr\ADR-0001-project-vision-as-source-of-truth.md
Get-Content -Raw C:\Users\alten\projects\dev-learning-cockpit\journal\001-create-project-vision.md
Get-Content -Raw C:\Users\alten\projects\dev-learning-cockpit\journal\244-enforce-journal-adr-traceability.md
Get-Content -Raw C:\Users\alten\projects\dev-learning-cockpit\tests\DevLearningCockpit.ArchitectureTests\ProjectReferenceTests.cs
Get-Content -Raw C:\Users\alten\projects\dev-learning-cockpit\global.json
dotnet --info
Test-Path C:\Users\alten\projects\cqrs-order-read-model-api
git status --short
New-Item -ItemType Directory -Path C:\Users\alten\projects\cqrs-order-read-model-api,C:\Users\alten\projects\cqrs-order-read-model-api\docs,C:\Users\alten\projects\cqrs-order-read-model-api\docs\adr,C:\Users\alten\projects\cqrs-order-read-model-api\journal
git init -b main C:\Users\alten\projects\cqrs-order-read-model-api
```

---

## Explicacao Tecnica

O primeiro commit escolhe documentar antes de implementar.

Isso e importante porque o valor deste projeto nao sera medido apenas pelo endpoint final, mas pela
qualidade da narrativa tecnica que o repositorio produz. Em entrevista Senior, nao basta mostrar que
o sistema funciona; e preciso mostrar por que ele foi desenhado desse jeito, onde o escopo foi
deliberadamente contido e quais compromissos arquiteturais foram assumidos.

`PROJECT_VISION.md` concentra esse contexto. Ele define que o projeto nao sera um produto grande,
quais fases fazem parte do laboratorio e quais itens ficam fora de escopo.

O README, por sua vez, abre a conversa com quem chega pelo GitHub. Ele nao substitui a visao, mas
aponta claramente o tema central do laboratorio e ja antecipa as decisoes que eu quero ser capaz de
defender em entrevista.

O ADR-0001 formaliza uma licao importante: visao de produto e ADR nao competem. Cada artefato
explica uma camada diferente do sistema.

---

## Conceitos Estudados

- governanca tecnica em repositorios de portfolio;
- diferenca entre README, Journal e ADR;
- definicao intencional de escopo;
- rastreabilidade historica;
- construcao de um artefato ensinavel.

---

## Alternativas Consideradas

### Comecar direto pela solution .NET

Isso aceleraria o primeiro endpoint, mas sem um critero de escopo o projeto correria mais risco de
crescer de forma oportunista.

### Usar apenas README

O README ajuda onboarding, mas mistura preocupacoes demais para ser a fonte de verdade estrategica.

### Usar apenas Journals e ADRs

Journals explicam incrementos locais. ADRs explicam decisoes especificas. O projeto ainda precisava de
um lugar para registrar intencao, limites e roadmap.

---

## Trade-offs

- criar documentacao antes de codigo reduz velocidade inicial;
- em troca, aumenta alinhamento e reduz risco de escopo inflado;
- manter mais de um artefato documental gera mais manutencao;
- em troca, cada documento assume uma responsabilidade clara.

---

## O Que Aprendi Neste Commit

Aprendi que portfolio senior forte nao depende apenas de "ter features". Ele depende de mostrar
criterio.

Uma fundacao documental bem definida melhora a qualidade dos proximos commits e torna o historico do
repositorio parte do artefato tecnico que sera avaliado.

---

## Proximo Passo

Criar a solution .NET 9, os projetos base do backend e os primeiros guardrails de arquitetura para
que os proximos commits continuem pequenos e auditaveis.
