# ADR-0002 - Separate Write Model from Read Model

## Contexto

O objetivo do laboratorio e demonstrar CQRS leve com projecoes e consistencia eventual.

Se escrita e leitura nascerem no mesmo modelo e no mesmo fluxo sincrono, o projeto perde justamente a
pressao arquitetural que deveria tornar explicitos seus trade-offs.

## Problema

Precisamos de uma estrutura que permita:

- modelar o comando de criacao de pedido sem depender de consultas;
- preparar o sistema para uma projecao assincrona posterior;
- tornar a distancia entre escrita e leitura algo observavel;
- manter o projeto pequeno sem cair em cerimonia excessiva.

## Alternativas

### Um unico modelo para escrita e leitura

Vantagem: menor numero de tipos e menos infraestrutura inicial.

Desvantagem: esconde a motivacao central do laboratorio e reduz o valor do projeto como demonstracao
de CQRS.

### Separar apenas por convencao em codigo

Vantagem: menos detalhes de persistencia no inicio.

Desvantagem: a separacao ficaria abstrata demais e facil de violar conforme o codigo crescer.

### Separar write model e read model desde a arquitetura base

Vantagem: a intencao do laboratorio fica clara desde cedo e a projecao assincrona encontra uma
estrutura pronta para evoluir.

Desvantagem: aumenta o bootstrap em comparacao com um CRUD simples.

## Decisao

Separar write model e read model como partes distintas da arquitetura.

Nesta fase inicial, o foco ainda esta na escrita, mas o host e a configuracao ja passam a prever
paths independentes para write model e read model. Os proximos commits usarao essa separacao para
introduzir outbox, projecao e consultas com consistencia eventual.

## Consequencias

- a arquitetura fica mais fiel ao objetivo do laboratorio;
- a escrita pode evoluir sem acoplamento prematuro com consultas;
- a leitura futura podera nascer como projecao dedicada;
- o codigo ganha mais moving parts do que um CRUD unico, mas de forma deliberada e estudavel.
