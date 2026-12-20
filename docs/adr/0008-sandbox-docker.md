# ADR 0008: Execução de agentes em sandbox Docker

- **Estado:** Aceite
- **Data:** 2026-11-22

## Contexto

Agentes de IA executam código e comandos. Sem isolamento, um erro ou um comportamento inesperado pode afetar a máquina ou expor segredos.

## Decisão

Cada execução corre num contentor Docker próprio, com limites de tempo, memória e CPU, acesso apenas ao repositório de trabalho e sem acesso direto aos segredos do sistema. A implementação é feita na Fase 4.

## Consequências

- Segurança e reprodutibilidade desde o início.
- Maior complexidade na Fase 4 e consumo de recursos locais (a memória do WSL está limitada).
- Os segredos necessários (por exemplo token do GitHub) passam por mecanismos controlados, nunca em texto simples.
