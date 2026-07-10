# ADR-0005 - Use a Local Learning Dashboard for CQRS Observability

## Contexto

O projeto nasceu como laboratorio backend-first para portfolio e entrevistas, mas o fluxo de CQRS
com outbox e consistencia eventual ainda pode parecer abstrato para quem vem de frontend ou esta
aprendendo backend.

A implementacao atual ja prova o comportamento por testes, logs e consultas em banco, porem isso
exige leitura tecnica mais densa e dispersa entre varios pontos do sistema.

## Problema

Precisamos decidir como tornar o fluxo estudavel e visual sem transformar o laboratorio em produto
com interface publica.

## Alternativas

### Manter apenas API, logs e SQL

Vantagem: mantem o laboratorio estritamente backend-only.

Desvantagem: a curva de compreensao continua alta para quem ainda nao enxerga bem a relacao entre
write model, outbox, worker e read model.

### Embutir uma UI de produto no projeto principal

Vantagem: experiencia unica para rodar tudo junto.

Desvantagem: descaracteriza o laboratorio, aumenta escopo e desvia a conversa de entrevista para uma
interface que nao faz parte do valor arquitetural principal.

### Criar uma dashboard local de observabilidade e aprendizado

Vantagem: deixa o fluxo visivel e ensinavel sem mudar a natureza do sistema.

Desvantagem: adiciona uma app a mais para manter e exige endpoints de observabilidade.

## Decisao

Criar uma dashboard local em Blazor Server, separada da API principal, para visualizar o fluxo de
CQRS em tempo real.

Essa dashboard existe como ferramenta de estudo e demonstracao local. Ela consome a API principal e
endpoints de observabilidade voltados a aprendizado. Nao faz parte de um produto publico nem muda a
responsabilidade do backend principal.

## Consequencias

- o laboratorio continua defendivel como backend-first;
- o fluxo `write model -> outbox -> worker -> read model` fica visual e concreto;
- pessoas vindas de frontend conseguem estudar o comportamento sem depender de leitura profunda de
  cada commit;
- a API passa a ter uma superficie adicional de observabilidade, explicitamente posicionada como
  apoio didatico local.
