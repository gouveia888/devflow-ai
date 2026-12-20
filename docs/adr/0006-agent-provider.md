# ADR 0006: Abstração IAgentProvider e provider Mock

- **Estado:** Aceite
- **Data:** 2026-11-22

## Contexto

O projeto deve ser independente de fornecedores de IA. O hardware local (GPU de 4 GB) limita os modelos locais, e as APIs comerciais são pagas.

## Decisão

Interface `IAgentProvider` na camada `Application`. O primeiro provider é um **Mock** que simula logs e resultados sem usar IA, para validar o fluxo completo e os testes. Depois entram providers reais (OpenCode, e outros mais tarde).

## Consequências

- Fluxo ponta a ponta testável, rápido e gratuito.
- Trocar de fornecedor é uma questão de configuração.
- O contrato deve ser desenhado com cuidado para não refletir só um fornecedor.
