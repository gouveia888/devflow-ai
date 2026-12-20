# Requisitos do DevFlow AI

## 1. Visão

Plataforma para gerir projetos de software e orquestrar agentes de IA que executam tarefas de desenvolvimento, com supervisão humana, rastreabilidade completa e independência de fornecedores.

## 2. Critérios de sucesso

**MVP:** criar uma Task num quadro Kanban, atribuí-la a um agente, acompanhar a execução em tempo real, receber um Pull Request no GitHub e aprová-lo ou rejeitá-lo.

| Nível | Critério |
|---|---|
| Técnico | Um agente trabalha num branch isolado e abre um PR sem intervenção manual; cada execução é reproduzível; trocar de fornecedor de IA não altera o domínio nem a UI. |
| Produto | O próprio projeto é gerido no DevFlow AI (*dogfooding*); a taxa de PRs aceites sem grande retrabalho aumenta; o tempo entre "Task criada" e "PR pronto" diminui. |
| Aprendizagem/negócio | Portefólio sólido (arquitetura, testes, CI/CD, documentação); custos controlados por Task, projeto e agente. |

## 3. Âmbito da versão 1

- Um único utilizador (sem autenticação complexa; preparado para evoluir).
- Interface em inglês e português de Portugal.
- Documentação em português de Portugal.
- Apenas ferramentas gratuitas.

## 4. Requisitos não funcionais

| Id | Requisito |
|---|---|
| RNF-01 | Os agentes executam em contentores isolados, com limites de tempo e memória. |
| RNF-02 | Segredos (tokens, chaves) nunca são guardados em texto simples nem expostos aos agentes. |
| RNF-03 | Toda a ação relevante (humana ou de agente) fica registada em audit log. |
| RNF-04 | O domínio não depende de fornecedores de IA (abstração `IAgentProvider`). |
| RNF-05 | Texto da interface totalmente localizável (`.resx`). |
| RNF-06 | Logging estruturado com Serilog. |
| RNF-07 | Cobertura de testes nas regras de domínio e casos de uso. |

## 5. Épicos

| Id | Épico | Fase |
|---|---|---|
| E1 | Projetos | 1 |
| E2 | Backlog (Epics, User Stories, Tasks) | 1 |
| E3 | Quadro Kanban | 2 |
| E4 | Agentes e Skills | 3 |
| E5 | Execução de agentes | 4 |
| E6 | Integração Git/GitHub | 5 |
| E7 | Observabilidade e custos | 6 |
| E8 | Transversal (i18n, logging, CI/CD, documentação) | 0 a 7 |

## 6. Histórias de utilizador

### E1 Projetos
- **US-101** Como utilizador, quero criar um projeto com nome e descrição, para organizar o meu trabalho.
- **US-102** Como utilizador, quero editar e arquivar projetos, para manter a lista atual.
- **US-103** Como utilizador, quero registar o contexto do projeto (convenções, decisões, glossário), para que os agentes o usem.
- **US-104** Como utilizador, quero associar um repositório Git ao projeto.

### E2 Backlog
- **US-201** Como utilizador, quero criar Epics dentro de um projeto.
- **US-202** Como utilizador, quero criar User Stories dentro de um Epic.
- **US-203** Como utilizador, quero criar Tasks dentro de uma User Story, com estado, prioridade, descrição e controlo de tempo.
- **US-204** Como utilizador, quero mover Tasks entre estados (*Por fazer, Em curso, Em revisão, Concluída*), com regras de transição válidas.

### E3 Quadro Kanban
- **US-301** Como utilizador, quero ver as Tasks num quadro Kanban por projeto.
- **US-302** Como utilizador, quero arrastar Tasks entre colunas.
- **US-303** Como utilizador, quero ver alterações em tempo real sem recarregar a página.

### E4 Agentes e Skills
- **US-401** Como utilizador, quero definir agentes especializados (nome, função, provider, modelo).
- **US-402** Como utilizador, quero criar Skills reutilizáveis e versionadas.
- **US-403** Como utilizador, quero definir regras de programação por projeto.
- **US-404** Como utilizador, quero atribuir uma Task a um agente.

### E5 Execução de agentes
- **US-501** Como utilizador, quero lançar uma execução e vê-la entrar numa fila.
- **US-502** Como utilizador, quero acompanhar os logs da execução em tempo real.
- **US-503** Como utilizador, quero cancelar uma execução em curso.
- **US-504** Como utilizador, quero que cada execução guarde o prompt, as Skills, o modelo e o contexto usados.

### E6 Git/GitHub
- **US-601** O agente trabalha num branch próprio e faz commits.
- **US-602** O sistema abre um Pull Request com a descrição da Task.
- **US-603** Como utilizador, quero aprovar ou rejeitar o resultado de uma execução.

### E7 Observabilidade
- **US-701** Como utilizador, quero ver tokens, duração e custo por execução, Task e projeto.
- **US-702** Como utilizador, quero definir orçamentos que param o agente ao serem atingidos.
- **US-703** Como utilizador, quero consultar o audit log.

### E8 Transversal
- **US-801** Alternar o idioma da interface entre inglês e português de Portugal.
- **US-802** Pipeline de CI a compilar e testar em cada alteração.
- **US-803** Documentação mantida em `docs/` (requisitos e ADRs).

## 7. Entidades-núcleo (v1)

`Project`, `Epic`, `UserStory`, `WorkItem`, `Agent`, `Skill`, `CodingRule`, `ProjectContext`, `AgentRun`, `RunLog`, `Repository`.

## 8. Fluxo-chave

```
UI -> API -> cria AgentRun (Queued) -> Worker lê a fila -> prepara sandbox
-> executa provider -> logs em tempo real (SignalR)
-> branch/commit/PR -> AgentRun (Completed) -> revisão humana
```
