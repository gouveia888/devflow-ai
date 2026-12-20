# DevFlow AI

Plataforma web de gestão de projetos de software e orquestração de agentes de Inteligência Artificial.

> Estado: **Fase 0 concluída** (fundações). Em desenvolvimento ativo, ainda sem funcionalidades para o utilizador final.

## Objetivo

Gerir projetos (Epics, User Stories, Tasks), organizá-los em quadros Kanban e atribuir tarefas a agentes de IA especializados, mantendo o humano no controlo (os agentes propõem, o humano aprova). A plataforma é independente de fornecedores de IA.

## Tecnologias

| Área | Escolha |
|---|---|
| Frontend | Blazor Web App (interatividade Server) + MudBlazor |
| Backend | ASP.NET Core Web API (.NET 10 LTS) |
| Base de dados | PostgreSQL 17 + Entity Framework Core |
| Tempo real | SignalR |
| Agentes | Agent Worker independente |
| Testes | xUnit |
| CI/CD | GitHub Actions |
| Contentores | Docker |

## Estrutura

```
src/
  DevFlowAI.Domain          Entidades e regras de negócio (sem dependências)
  DevFlowAI.Application     Casos de uso, interfaces e DTOs
  DevFlowAI.Infrastructure  EF Core, GitHub, providers de agentes
  DevFlowAI.Api             Web API e hubs SignalR
  DevFlowAI.Web             Blazor Web App e ViewModels
  DevFlowAI.AgentWorker     Serviço de execução de agentes
tests/                      Testes xUnit
docs/                       Requisitos e decisões de arquitetura (ADRs)
docker/                     Docker Compose para desenvolvimento local
```

Regra de dependências: `Domain` não depende de nada; `Application` depende só de `Domain`; `Infrastructure` e as aplicações (`Api`, `Web`, `AgentWorker`) dependem de `Application`.

## Pré-requisitos

- .NET 10 SDK
- Docker Desktop (com WSL2 no Windows)
- Git

## Como arrancar

```powershell
# 1. Base de dados (PostgreSQL em Docker)
docker compose -f docker/docker-compose.yml up -d

# 2. Compilar e testar
dotnet build
dotnet test
```

### Palavra-passe da base de dados

Por omissão, o Compose usa uma palavra-passe de desenvolvimento, válida apenas localmente (a porta só aceita ligações de `127.0.0.1`). Para usar outra, cria `docker/.env`:

```
POSTGRES_PASSWORD=a_tua_palavra_passe
```

O ficheiro `.env` está no `.gitignore` e **nunca** deve ser enviado para o repositório. A palavra-passe só é aplicada quando o volume é criado; para a alterar depois, corre `docker compose -f docker/docker-compose.yml down -v` (apaga os dados).

## Documentação

- [Requisitos](docs/requisitos.md)
- [Decisões de arquitetura (ADRs)](docs/adr/)

## Plano de fases

| Fase | Objetivo |
|---|---|
| 0 | Fundações: estrutura, Docker, CI, documentação |
| 1 | Gestão de projetos: Projects, Epics, Stories, Tasks |
| 2 | Quadro Kanban com tempo real |
| 3 | Agentes, Skills, regras e contexto do projeto |
| 4 | Agent Worker e primeiro provider (mock, depois OpenCode) |
| 5 | Integração Git/GitHub: branch, commit, PR |
| 6 | Observabilidade: tokens, custos, orçamentos |
| 7 | Endurecimento, CI/CD completo e versão 1.0 |

## Princípio de custos

O projeto usa apenas ferramentas gratuitas ou de código aberto. Serviços pagos (modelos comerciais, alojamento cloud) só serão integrados mais tarde, como opcionais, quando acrescentarem valor claro.
