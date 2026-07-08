# ADR-0003 - Use Transactional Outbox for Order Events

## Contexto

O laboratorio precisa projetar um read model a partir do evento `OrderPlaced`.

Se esse evento for publicado por fora da transacao de escrita, o sistema pode cair no estado mais
ruim para CQRS: pedido salvo sem evento correspondente, ou evento emitido sem pedido persistido.

## Problema

Precisamos de uma forma simples e ensinavel de garantir que:

- o pedido e o evento nascam juntos;
- o worker futuro tenha uma fonte confiavel de mensagens pendentes;
- a arquitetura mostre o trade-off entre consistencia local e propagacao assincrona.

## Alternativas

### Publicar o evento diretamente depois do `SaveChanges`

Vantagem: codigo menor no curto prazo.

Desvantagem: abre uma janela em que o pedido pode ser persistido e o evento nao.

### Publicar o evento antes da persistencia

Vantagem: o evento nasce cedo.

Desvantagem: abre o risco inverso, com evento emitido sem pedido confirmado.

### Persistir o evento em outbox na mesma transacao do write model

Vantagem: pedido e evento ficam atomicamente registrados no banco de escrita.

Desvantagem: exige tabela adicional, serializacao e um worker posterior para entrega/projecao.

## Decisao

Usar transactional outbox para eventos de pedido.

Ao criar um pedido, a aplicacao persiste o agregado `Order` e um `OutboxMessage` correspondente ao
evento `OrderPlaced` na mesma unidade de trabalho do write model.

## Consequencias

- o read model futuro passa a ter uma fonte confiavel de eventos pendentes;
- a falha entre escrita e projecao deixa de ser perda de evento e passa a ser atraso observavel;
- o sistema ganha um componente extra, mas em troca demonstra um trade-off importante de arquitetura
  senior.
