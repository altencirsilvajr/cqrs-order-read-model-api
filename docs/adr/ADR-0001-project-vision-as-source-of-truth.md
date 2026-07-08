# ADR-0001 - Project Vision as Source of Truth

## Contexto

Este repositorio sera construido como uma sequencia de commits pequenos com Journal obrigatorio por
commit e ADRs para decisoes tecnicas relevantes.

Esse processo gera boa rastreabilidade, mas tambem cria um risco: a intencao do laboratorio pode se
fragmentar entre commits locais, ADRs especificos e README operacional.

## Problema

Precisamos de um artefato estavel que explique:

- que laboratorio esta sendo construido;
- por que ele existe;
- quais restricoes nao podem ser quebradas;
- qual fluxo vertical define o escopo;
- como decidir quando o projeto correr o risco de crescer demais.

Sem isso, o repositorio pode ficar correto por commit, mas incoerente como portfolio.

## Alternativas

### Manter apenas README

Vantagem: facil descoberta.

Desvantagem: README tende a misturar onboarding, comandos, status e visao de produto.

### Manter apenas Journals

Vantagem: forte rastreabilidade historica.

Desvantagem: Journals explicam incrementos locais, nao uma fonte de verdade consolidada.

### Manter apenas ADRs

Vantagem: decisoes ficam registradas com contexto e consequencias.

Desvantagem: ADR nao deve virar documento de produto, escopo e roadmap.

### Criar `PROJECT_VISION.md`

Vantagem: cria um documento unico para produto, restricoes, escopo e contrato de aprendizado.

Desvantagem: exige manutencao quando a direcao do laboratorio mudar.

## Decisao

Criar `PROJECT_VISION.md` na raiz do repositorio como fonte de verdade estrategica do projeto.

Esse arquivo orienta README, ADRs, Journals e futuras decisoes de implementacao, sem substituir a
responsabilidade de nenhum desses artefatos.

## Consequencias

- o repositorio ganha contexto estrategico desde o primeiro commit;
- fica mais facil explicar por que o projeto continua pequeno;
- o historico pode focar em aprendizado incremental sem repetir toda a visao;
- futuras decisoes podem ser comparadas contra uma referencia estavel;
- o arquivo precisara ser atualizado se o escopo do laboratorio mudar.
