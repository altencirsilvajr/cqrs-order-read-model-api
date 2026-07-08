# CQRS Order Read Model API - Project Vision

## Produto

O CQRS Order Read Model API e um laboratorio vertical pequeno para demonstrar separacao entre escrita
e leitura em um backend .NET 9.

Ele nao tenta ser um e-commerce completo. Ele existe para mostrar, em um escopo estudavel, como um
pedido nasce no write model, gera um evento, entra em uma transactional outbox, e so depois aparece
no read model por meio de uma projecao assincrona.

O objetivo principal nao e volume de features. O objetivo e densidade tecnica com rastreabilidade
historica suficiente para portfolio, GitHub, LinkedIn e entrevistas de nivel Senior.

## Problema

Muitos projetos de portfolio mostram CRUDs lineares e sincronos.

Isso ajuda a demonstrar framework fluency, mas raramente demonstra:

- separacao entre modelo de escrita e leitura;
- motivacao para outbox transacional;
- trade-offs de consistencia eventual;
- idempotencia em projetores;
- exposicao explicita de projection lag;
- capacidade de explicar por que o read model pode atrasar o write model.

Sem esse tipo de laboratorio, o candidato pode ate dizer que conhece CQRS, mas nao consegue mostrar
uma implementacao pequena, clara e defendivel.

## Usuario Principal

O usuario principal sou eu mesmo como engenheiro construindo um artefato de estudo e demonstracao.

O usuario secundario e o avaliador tecnico:

- recrutador tecnico;
- entrevistador senior/staff;
- lider de engenharia;
- colega revisando o GitHub.

Esse usuario quer entender rapidamente se as decisoes foram intencionais, se os trade-offs foram
aceitos conscientemente e se o historico do repositorio ensina algo alem do happy path.

## Objetivos de Portfolio

- Demonstrar backend .NET 9 pequeno, vertical e tecnicamente denso.
- Mostrar CQRS leve sem transformar o projeto em um produto gigante.
- Demonstrar transactional outbox como mecanismo de integracao interna.
- Demonstrar worker de projecao e idempotencia basica.
- Expor eventual consistency como comportamento explicito da API.
- Produzir historico de commits pequenos com Journal por commit.
- Produzir ADRs suficientes para defender decisoes em entrevista.

## Objetivos Tecnicos

- Construir uma API backend-only com ASP.NET Core e Minimal APIs.
- Usar `net9.0` em toda a solution.
- Modelar write model e read model com persistencia separada.
- Persistir eventos de dominio relevantes em uma outbox transacional.
- Processar a outbox com um worker em background.
- Projetar um `OrderSummary` para consulta rapida no read model.
- Expor diferenca entre estado de escrita e estado de leitura quando houver atraso de projecao.
- Cobrir o fluxo com testes automatizados suficientes para explicar a arquitetura com seguranca.

## Restricoes Arquiteturais

- .NET 9 / `net9.0`.
- Backend-only.
- Sem UI publica.
- Sem produto gigante.
- Commits atomicos.
- Journal obrigatorio para cada commit.
- Todo Journal deve declarar rastreabilidade ADR.
- Toda decisao tecnica relevante deve ter ADR.
- README deve conter a secao `Decisoes Que Eu Consigo Defender Em Entrevista`.
- O processo de trabalho deve usar `C:\Users\alten\projects\dev-learning-cockpit` como referencia.

## Principios de Engenharia

- Preferir coesao vertical a volume horizontal de features.
- Separar responsabilidades quando isso tornar trade-offs mais ensinaveis.
- Tornar estados assincronos observaveis em vez de esconde-los.
- Evitar abstrair cedo demais; abstrair apenas quando a pressao aparecer no fluxo.
- Manter codigo pequeno, testavel e facil de narrar em entrevista.
- Fazer commits que contem uma historia tecnicamente revisavel.
- Registrar o "por que" em ADRs e o "como evoluiu" em Journals.

## Escopo do Laboratorio

O laboratorio deve cobrir exatamente este fluxo:

1. criar pedido no write model;
2. registrar evento `OrderPlaced`;
3. persistir o evento na outbox;
4. projetar `OrderSummary` no read model por worker;
5. consultar pedido pelo read model;
6. expor atraso de projecao quando a leitura ainda nao alcancou a escrita.

Tudo que estiver fora desse fluxo entra primeiro como "nao escopo".

## Fora de Escopo

- autenticacao/autorizacao;
- UI web;
- saga distribuida;
- mensageria externa;
- pagamento;
- estoque;
- cancelamento de pedido;
- multi-tenant;
- observabilidade completa de producao;
- deploy cloud.

## ADRs Esperadas

- ADR-0001: Project vision as source of truth.
- ADR-0002: Separate write model from read model.
- ADR-0003: Use transactional outbox for order events.
- ADR-0004: Accept eventual consistency for order summary reads.

## Roadmap Inicial

### Fase 1 - Governanca

- criar `PROJECT_VISION.md`;
- criar README inicial;
- criar ADR-0001;
- iniciar o repositorio Git;
- definir governanca de Journal e ADR.

### Fase 2 - Solution Base

- criar solution .NET 9;
- criar projetos `Domain`, `Application`, `Infrastructure`, `Web` e testes;
- configurar referencias de projeto;
- adicionar testes de arquitetura para guardrails do repositorio.

### Fase 3 - Write Model

- modelar `Order`;
- criar caso de uso de criacao de pedido;
- persistir o pedido no write store;
- emitir `OrderPlaced`.

### Fase 4 - Outbox

- mapear mensagem de outbox;
- gravar evento junto da transacao do write model;
- preparar leitura de mensagens pendentes.

### Fase 5 - Projection Worker

- criar worker em background;
- ler mensagens pendentes;
- projetar `OrderSummary`;
- garantir idempotencia basica;
- marcar mensagem processada.

### Fase 6 - Read API

- consultar `OrderSummary`;
- detectar quando a escrita existe e a leitura ainda nao;
- expor projection lag de forma explicita na API.

### Fase 7 - Hardening

- adicionar testes de unidade e integracao do fluxo vertical;
- atualizar README com argumentos de entrevista;
- revisar ADRs e Journals para consistencia historica.

## Contrato de Aprendizado

Cada commit deve responder:

- o que foi construido;
- por que isso existe;
- que trade-off foi aceito;
- como isso ajuda a defender a arquitetura em entrevista;
- qual ADR cobre a decisao;
- qual e o proximo passo natural.

## Riscos Conhecidos

- o worker em processo unico nao simula uma topologia distribuida real;
- duas persistencias diferentes aumentam a clareza, mas tambem aumentam a necessidade de
  idempotencia;
- consistencia eventual pode confundir leitores se o lag nao for exposto explicitamente;
- usar um laboratorio pequeno exige disciplina para nao escalar o escopo alem do necessario.

## Decisoes Iniciais

- a visao do projeto vive em `PROJECT_VISION.md`;
- os ADRs vivem em `docs/adr/`;
- os Journals vivem em `journal/`;
- o historico Git faz parte do artefato de portfolio;
- o primeiro commit registra a governanca antes da implementacao.
