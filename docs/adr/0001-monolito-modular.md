# ADR 0001: Monólito modular com Agent Worker separado

- **Estado:** Aceite
- **Data:** 2026-11-22

## Contexto

O projeto tem um único programador e um único utilizador inicial. Microserviços trariam complexidade operacional sem benefício atual.

## Decisão

Uma única solution com módulos bem separados por projeto. O **Agent Worker** é o único processo separado desde o início, porque a execução de agentes exige isolamento, é demorada e deve poder falhar sem afetar a API.

## Consequências

- Desenvolvimento, testes e deployment simples.
- Extrair outros módulos para serviços no futuro continua possível, graças à separação em camadas.
- É preciso respeitar as fronteiras entre módulos por disciplina (e, mais tarde, por testes de arquitetura).
