# ADR 0003: Blazor Web App (Server), MudBlazor e ViewModels leves

- **Estado:** Aceite
- **Data:** 2026-11-22

## Contexto

Interface web rica para um único utilizador, em C#, com atualizações em tempo real e sem custos de licenciamento.

## Decisão

Blazor Web App com interatividade **Server**, biblioteca de componentes **MudBlazor** (código aberto) e **ViewModels simples**, com âmbito por página/componente, para separar a lógica de UI dos dados (padrão MVVM). Sem frameworks MVVM adicionais.

## Consequências

- Reutiliza o SignalR já presente no Blazor Server.
- Menos código JavaScript.
- Cada interação depende da ligação ao servidor, o que é aceitável para uma ferramenta de uso próprio.
- Se for preciso, páginas específicas podem passar para interatividade WebAssembly mais tarde.
