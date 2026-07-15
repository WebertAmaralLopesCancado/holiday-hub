# TASK-001 — Bootstrap Solution and Project References

## Status

VERIFIED

## Objective

Criar a estrutura de solução .NET vazia, com os projetos e referências entre projetos definidos por ADR-001, sem nenhuma regra de negócio.

## Why

Nenhuma outra TASK de backend pode existir sem a estrutura física de projetos e a direção de dependência (Domain ← Application ← Infrastructure/Api/Worker) estar corretamente configurada. Esta TASK materializa ADR-001 e viabiliza todas as TASKs de backend subsequentes. O bootstrap do workspace Angular é uma responsabilidade técnica distinta (framework, gerenciador de pacotes e ferramentas de build totalmente diferentes) e pertence exclusivamente a TASK-026, mantendo esta TASK com um único contexto técnico coerente (.NET).

## Requirements

NFR-002

## SDD References

SDD-001
- Design (organização Domain/Application/Infrastructure/Api/Worker)
- Components

## ADR References

ADR-001 (Solution Architecture and Project Boundaries)

## Dependencies

None.

## Scope

- Criar a solution .NET (`HolidayHub.sln`) com os projetos: `HolidayHub.Domain`, `HolidayHub.Application`, `HolidayHub.Infrastructure`, `HolidayHub.Api`, `HolidayHub.Worker`.
- Criar os projetos de teste espelhados: `HolidayHub.Domain.Tests`, `HolidayHub.Application.Tests`, `HolidayHub.Infrastructure.Tests`, `HolidayHub.Api.Tests`.
- Configurar as referências de projeto respeitando a direção de dependência de ADR-001: Domain sem dependências; Application → Domain; Infrastructure → Application, Domain; Api → Application, Infrastructure; Worker → Application, Infrastructure.
- Garantir `dotnet restore` bem-sucedido para toda a solução.
- Adicionar um teste trivial (placeholder) em cada projeto de teste .NET, apenas para provar que o projeto de teste compila e executa.

## Out of Scope

- Qualquer entidade, interface, serviço, controller ou componente com comportamento de negócio.
- Qualquer pacote de acesso a dados (EF Core) além do necessário para o projeto compilar vazio.
- Configuração de CI/CD.
- **Workspace Angular/frontend (`frontend/holiday-hub-web`), `package.json`, `angular.json` ou qualquer código TypeScript.** A criação e o bootstrap do workspace Angular são responsabilidade exclusiva de TASK-026 — esta TASK não cria, não configura e não builda nada relacionado a Angular/npm.

## TDD Cycle

### RED

Não aplicável no sentido de comportamento de negócio (não há regra a falhar). O "RED" desta TASK é a ausência da solução/projetos: `dotnet build` e `dotnet test` falham porque a solução não existe.

### GREEN

A solução e os projetos existem, compilam (`dotnet build`), e cada projeto de teste executa com sucesso um teste trivial (placeholder) que apenas confirma que o projeto de teste está corretamente configurado (ex.: `Assert.True(true)` ou equivalente mínimo).

### REFACTOR

Não aplicável nesta TASK (não há lógica a refatorar). Ajustes permitidos: nomes de pastas/namespaces, desde que a direção de dependência de ADR-001 seja respeitada.

## Test Scenarios

- **TS-001**
  Given: a solução `HolidayHub.sln` com os cinco projetos de produção e quatro projetos de teste criados.
  When: `dotnet build` é executado na raiz da solução.
  Then: o build é concluído sem erros.

- **TS-002**
  Given: os projetos de teste `HolidayHub.Domain.Tests`, `HolidayHub.Application.Tests`, `HolidayHub.Infrastructure.Tests`, `HolidayHub.Api.Tests` criados com um teste trivial cada.
  When: `dotnet test` é executado na raiz da solução.
  Then: todos os testes triviais passam.

- **TS-003**
  Given: a solução `HolidayHub.sln` com os projetos de produção referenciados conforme ADR-001.
  When: as referências de projeto são inspecionadas (ex.: `dotnet list reference` por projeto, ou revisão dos `.csproj`).
  Then: `HolidayHub.Domain` não referencia nenhum outro projeto; `HolidayHub.Application` referencia apenas `HolidayHub.Domain`; `HolidayHub.Infrastructure` referencia `HolidayHub.Application`/`HolidayHub.Domain`; `HolidayHub.Api` e `HolidayHub.Worker` referenciam `HolidayHub.Application`/`HolidayHub.Infrastructure` — nenhuma referência circular ou invertida existe.

Nota sobre TS-001/TS-002/TS-003: são testes estruturais/triviais (scaffolding), não regras de negócio — sua única finalidade é provar que a solução restaura, compila, os projetos de teste executam, e a direção de dependência de ADR-001 é respeitada antes que qualquer TASK de Domain/Application seja iniciada. Nenhum teste de regra de negócio é criado nesta TASK.

## Implementation Notes

- Direção de dependência obrigatória (ADR-001): `HolidayHub.Domain` não referencia nenhum outro projeto; `HolidayHub.Application` referencia apenas `HolidayHub.Domain`; `HolidayHub.Infrastructure` referencia `HolidayHub.Application` e `HolidayHub.Domain`; `HolidayHub.Api` e `HolidayHub.Worker` referenciam `HolidayHub.Application` e `HolidayHub.Infrastructure`.
- Não adicionar pacotes NuGet de EF Core/HTTP/Polly nesta TASK — isso pertence às TASKs de Infrastructure (TASK-009 em diante).
- Não criar controllers, entidades ou qualquer código de domínio — isso pertence às TASKs seguintes.
- Esta TASK possui um único contexto técnico: a solução .NET. Nenhuma ferramenta, pacote ou artefato Angular/npm/TypeScript é tocado aqui — ver TASK-026.

## Expected Files

- `HolidayHub.sln`
- `src/HolidayHub.Domain/HolidayHub.Domain.csproj`
- `src/HolidayHub.Application/HolidayHub.Application.csproj`
- `src/HolidayHub.Infrastructure/HolidayHub.Infrastructure.csproj`
- `src/HolidayHub.Api/HolidayHub.Api.csproj`
- `src/HolidayHub.Worker/HolidayHub.Worker.csproj`
- `tests/HolidayHub.Domain.Tests/HolidayHub.Domain.Tests.csproj`
- `tests/HolidayHub.Application.Tests/HolidayHub.Application.Tests.csproj`
- `tests/HolidayHub.Infrastructure.Tests/HolidayHub.Infrastructure.Tests.csproj`
- `tests/HolidayHub.Api.Tests/HolidayHub.Api.Tests.csproj`

## Validation Commands

```
dotnet restore
dotnet build
dotnet test
```

## Acceptance Checklist

- [x] TS-001 implementado e verde
- [x] TS-002 implementado e verde
- [x] TS-003 implementado e verde
- [x] build executado com sucesso
- [x] regressão dos testes existentes executada (não aplicável — primeira TASK)
- [x] nenhum requisito fora do escopo implementado
- [x] nenhum artefato Angular/npm/TypeScript foi criado por esta TASK

## Harness Impact

HC-017 (contribui — estabelece o primeiro build bem-sucedido da solução, mantido por todas as TASKs subsequentes), HC-018 (contribui — estabelece o primeiro `dotnet test` bem-sucedido, mantido por todas as TASKs subsequentes) — execução consolidada em TASK-033.

## Completion Evidence

O Codex deverá apresentar:
- lista de arquivos/projetos criados;
- nenhum arquivo modificado (primeira TASK);
- descrição dos testes triviais criados por projeto;
- resultado do RED (ausência de solução/build falhando antes da TASK, se aplicável ao ambiente);
- resultado do GREEN (`dotnet build` e `dotnet test` executados com sucesso, saída completa);
- resultado da regressão (não aplicável nesta TASK);
- comandos executados;
- commit sugerido (mensagem descritiva do bootstrap).

## Handoff

Conclusão desbloqueia TASK-002 (Domain: Holiday entity and invariants).
