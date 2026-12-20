# ADR 0005: Fila de execuções em PostgreSQL

- **Estado:** Aceite
- **Data:** 2026-11-22

## Contexto

As execuções de agentes precisam de uma fila fiável. Soluções como RabbitMQ ou Redis acrescentam infraestrutura e complexidade.

## Decisão

Uma tabela de *jobs* em PostgreSQL, consumida pelo Worker com *polling* e bloqueio por linha (`FOR UPDATE SKIP LOCKED`). `LISTEN/NOTIFY` pode ser adicionado para reduzir a latência.

## Consequências

- Sem novas dependências; tudo gratuito e simples de operar.
- Transações consistentes com o resto dos dados.
- Escala limitada, mais que suficiente para o uso previsto. A fila fica atrás de uma interface para poder ser trocada.
