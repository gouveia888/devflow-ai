# ADR 0007: Localização com ficheiros .resx

- **Estado:** Aceite
- **Data:** 2026-11-22

## Contexto

A interface deve estar disponível em inglês e português de Portugal. Adiar a tradução obrigaria a rever todas as páginas.

## Decisão

Ficheiros `.resx` (`Strings.resx` em inglês como base e `Strings.pt-PT.resx`) com `IStringLocalizer<T>`. O idioma é escolhido na interface e guardado em *cookie*. Nenhum texto visível é escrito diretamente nos componentes.

## Consequências

- Mecanismo nativo e gratuito do .NET.
- Adicionar idiomas no futuro é só acrescentar um ficheiro.
- Maior disciplina no desenvolvimento: todo o texto passa pelos recursos.
