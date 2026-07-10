# 012 - Capture Blazor Dashboard Runtime Evidence

## Commit

`docs: capture blazor dashboard runtime evidence`

---

## Objetivo

Registrar uma prova versionada de que a dashboard local em Blazor e o fluxo de CQRS funcionam juntos
na pratica.

---

## Problema

Implementacao e testes automatizados ajudam, mas um laboratorio de portfolio fica mais forte quando
tambem possui evidencias humanas e reproduziveis de runtime.

Sem isso, a dashboard poderia existir no codigo sem uma prova clara de que realmente mostra a
transicao `Pending -> Projected`.

---

## Solucao

Este commit:

- atualiza o `README` para incluir a dashboard local;
- versiona um documento de runtime evidence com imagens e snapshots HTTP;
- passa a ignorar `output/` para evitar bancos temporarios no Git;
- deixa o repositório pronto para ser executado por outras pessoas sem adivinhacao de fluxo.

---

## Rastreabilidade ADR

ADR aplicado: `docs/adr/ADR-0005-use-a-local-learning-dashboard-for-cqrs-observability.md`.

Motivo: a evidencia demonstra que a dashboard cumpre o papel definido no ADR de tornar o fluxo
estudavel sem virar produto.

---

## Comandos Executados

```powershell
dotnet build CqrsOrderReadModelApi.sln
dotnet test CqrsOrderReadModelApi.sln
```

Execucao manual assistida para evidencia:

- subir API em `http://localhost:5242`
- subir dashboard em `http://localhost:5252`
- validar a UI com browser automation
- consultar endpoints de observabilidade
- consultar SQLite de write model e read model

---

## Explicacao Tecnica

O documento de evidencia cruza tres camadas:

- renderizacao visual da dashboard;
- snapshots HTTP da API de observabilidade;
- estado persistido em SQLite.

Essa triangulacao evita uma prova fraca. A UI nao esta so "bonita"; ela esta alinhada com os mesmos
dados que existem no write model, na outbox e no read model.

---

## Conceitos Estudados

- evidencia de runtime para portfolio tecnico;
- validacao cruzada entre UI, API e banco;
- demonstracao visual de consistencia eventual;
- curadoria de artefatos publicos para entrevista.

---

## Alternativas Consideradas

### Deixar apenas screenshots soltas fora do repo

Rapido, mas dificil de rastrear e pouco defendivel.

### Confiar apenas nos testes

Bom para corretude, mas menos forte para aprendizado e apresentacao.

### Versionar bancos SQLite gerados

Poluiria o repositório com artefatos de runtime descartaveis.

---

## Trade-offs

- manter evidencias visuais exige um pouco mais de documentacao;
- em troca, o projeto fica mais facil de entender para quem vem de frontend;
- ignorar `output/` evita ruido no Git;
- em troca, quem quiser reproduzir precisa executar o fluxo em vez de abrir um banco pronto.

---

## O Que Aprendi Neste Commit

Aprendi que uma boa evidencia para portfolio nao depende de um unico artefato. A combinacao de tela,
contrato HTTP e persistencia deixa o aprendizado muito mais confiavel.

---

## Proximo Passo

Publicar o repositório com esse pacote completo: codigo, ADRs, journals, README e runtime evidence.
