# ADR 0002: Arquitetura em camadas (Clean Architecture)

- **Estado:** Aceite
- **Data:** 2026-11-22

## Contexto

Pretende-se uma separação clara entre Domain, Application, Infrastructure e Presentation, e uma base preparada para crescer sem complexidade desnecessária.

## Decisão

Quatro camadas com as dependências a apontar para dentro: `Domain` não depende de nada; `Application` depende só de `Domain`; `Infrastructure` e as aplicações (`Api`, `Web`, `AgentWorker`) dependem de `Application`. O `Web` nunca referencia `Infrastructure`.

## Consequências

- Regras de negócio testáveis sem base de dados nem UI.
- Trocar tecnologias (por exemplo providers de IA) afeta só a `Infrastructure`.
- Mais ficheiros e interfaces do que numa aplicação simples; aceitável pelo ganho em manutenção.
