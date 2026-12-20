# ADR 0004: A API como único backend

- **Estado:** Aceite
- **Data:** 2026-11-22

## Contexto

É preciso decidir como a interface acede aos dados e como o Worker partilha a base de dados.

## Decisão

O `Web` comunica com a `Api` através de `HttpClient` tipado; a `Api` é o único backend de consulta e comandos. O `AgentWorker` acede à base de dados através da `Infrastructure`, partilhando a camada `Application`.

## Consequências

- Contrato de API claro, reutilizável por outros clientes no futuro.
- Um salto de rede adicional entre UI e dados.
- O Worker e a API partilham o mesmo modelo e casos de uso, evitando duplicação.
