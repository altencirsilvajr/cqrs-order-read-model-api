# 003 - Add Repository Governance Tests

## Commit

`test: add repository governance tests`

---

## Objetivo

Transformar as principais regras deste repositorio em guardrails executaveis.

---

## Problema

No momento, as regras mais importantes do laboratorio ainda dependem de disciplina manual:

- manter a direcao de dependencias entre projetos;
- garantir que todo Journal declare rastreabilidade ADR;
- garantir que o README preserve a secao voltada para defesa em entrevista.

Sem testes, essas regras podem ser esquecidas justamente quando o projeto comecar a ficar mais
interessante tecnicamente.

---

## Solucao

Foi criado um pequeno conjunto de testes de arquitetura em
`tests/CqrsOrderReadModelApi.ArchitectureTests`:

- `ArchitectureTestRepository` para localizar a raiz do repositorio;
- `ProjectReferenceTests` para proteger a direcao aprovada de dependencias;
- `JournalGovernanceTests` para exigir rastreabilidade ADR em todos os Journals;
- `ReadmeGovernanceTests` para exigir a secao de decisoes defendiveis em entrevista.

---

## Rastreabilidade ADR

ADR aplicado: `docs/adr/ADR-0001-project-vision-as-source-of-truth.md`.

Motivo: a visao do projeto ja define que o historico Git, os Journals e o README fazem parte do
artefato de portfolio. Este commit nao cria uma nova decisao arquitetural sobre produto; ele apenas
automatiza a verificacao de regras que ja decorrem da visao aprovada.

---

## Comandos Executados

```powershell
dotnet test CqrsOrderReadModelApi.sln
git status --short
```

---

## Explicacao Tecnica

Este commit faz uma coisa importante para um repositorio de estudo: ele trata governanca como parte
da arquitetura.

`ProjectReferenceTests` protege a direcao de dependencias porque, sem isso, seria facil o `Domain`
passar a conhecer `Infrastructure`, ou o `Web` absorver detalhes que deveriam viver em camadas
internas. Em um laboratorio pequeno, esse drift pode acontecer rapido e comprometer o valor
pedagogico do historico.

`JournalGovernanceTests` protege uma das regras mais valiosas deste projeto: cada commit precisa
explicar sua relacao com ADRs. Isso melhora a qualidade da trilha de aprendizado e tambem prepara o
repositorio para entrevista, porque deixa claro se uma mudanca criou uma decisao nova, aplicou uma
decisao existente ou foi apenas uma decisao local.

`ReadmeGovernanceTests` garante que o ponto de vista de entrevista nao desapareca do README conforme
o codigo crescer. Essa secao e parte do objetivo do projeto, nao um detalhe cosmetico.

---

## Conceitos Estudados

- architecture tests;
- testes de governanca;
- protecao da direcao de dependencias;
- documentacao como contrato verificavel;
- design de repositorio para portfolio.

---

## Alternativas Consideradas

### Depender apenas de revisao manual

Seria o caminho mais simples, mas deixaria regras importantes sujeitas a esquecimento.

### Usar apenas hooks locais de Git

Hooks poderiam bloquear alguns erros, mas nao sao uma superficie tao portavel e visivel quanto testes
versionados na solution.

### Esperar o projeto crescer para adicionar guardrails

Isso reduziria o esforco agora, mas permitiria que o drift nascesse justamente na fase em que a
arquitetura ainda esta mais facil de proteger.

---

## Trade-offs

- adicionar testes de governanca aumenta o bootstrap do projeto;
- em troca, reduz o custo de manter disciplina ao longo do historico;
- os testes acoplam parte da solution a convencoes de documentacao;
- em troca, essas convencoes deixam de ser apenas aspiracionais e passam a ser verificaveis.

---

## O Que Aprendi Neste Commit

Aprendi que portfolio senior nao depende so de boas decisoes. Ele depende de mostrar que essas
decisoes continuam protegidas quando o projeto evolui.

Quando a regra e objetiva o bastante, vale a pena transforma-la em teste.

---

## Proximo Passo

Comecar a implementacao do write model de pedidos e registrar formalmente a separacao entre write e
read model no ADR-0002.
