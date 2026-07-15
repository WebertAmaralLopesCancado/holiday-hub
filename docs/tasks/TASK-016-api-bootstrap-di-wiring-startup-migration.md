# TASK-016 — API: Bootstrap, DI Wiring and Startup Migration

## Status

VERIFIED

## Objective

Configurar o projeto `HolidayHub.Api` com injeção de dependência de Application/Infrastructure, aplicação automática de migrations no startup, e uma verificação de que o processo sobe e responde a uma requisição HTTP real.

## Why

É a fundação sobre a qual cada endpoint (TASK-017 a TASK-021) será adicionado incrementalmente; sem ela, nenhum teste de integração de API (`WebApplicationFactory`) é possível.

## Requirements

NFR-006, DEL-002

## SDD References

SDD-004
- Scope (rotas gerais)

SDD-002
- BR-002

## ADR References

ADR-001 (Solution Architecture and Project Boundaries), ADR-003 (Persistence Strategy), ADR-006 (Application Flow and API Contract Strategy)

## Dependencies

TASK-007, TASK-011

## Scope

- Configurar `Program.cs` de `HolidayHub.Api`: registrar `HolidayHubDbContext`, `IHolidayRepository`→`HolidayRepository`, `IHolidayService`→`HolidayService`, aplicar migrations automaticamente no startup (`Database.MigrateAsync()`).
- Adicionar uma rota mínima (ou usar a infraestrutura padrão do ASP.NET Core) que permita verificar, via `WebApplicationFactory`, que o processo sobe e responde a uma requisição HTTP com sucesso.
- Configurar o banco de dados de teste isolado (SQLite real, arquivo/conexão exclusiva por classe de teste — ADR-009).

## Out of Scope

- Qualquer endpoint de negócio (`POST`/`GET`/`PUT`/`DELETE` de `/api/holidays`) — TASK-017 em diante.
- Problem Details/health check (TASK-023/024).
- Swagger (TASK-022).

## TDD Cycle

### RED

Teste falha porque a API ainda não inicia corretamente com as dependências registradas: usar `WebApplicationFactory<Program>` para criar um cliente HTTP de teste e fazer uma requisição a uma rota mínima disponível, esperando uma resposta de sucesso.

### GREEN

Configurar `Program.cs` com o mínimo de DI/migrations necessário para o teste passar.

### REFACTOR

Organizar o registro de dependências em métodos de extensão (`AddApplication()`, `AddInfrastructure()`), mantendo o teste verde.

## Test Scenarios

- **TS-001**
  Given: a API configurada com `WebApplicationFactory<Program>` e um banco SQLite de teste isolado.
  When: uma requisição HTTP é feita a uma rota mínima disponível.
  Then: a resposta é bem-sucedida, confirmando que a API inicia e as dependências estão corretamente registradas.

- **TS-002**
  Given: a API iniciada pela primeira vez contra um banco de dados novo.
  When: o processo sobe.
  Then: a tabela `Holidays` é criada automaticamente (migrations aplicadas), sem intervenção manual (SDD-002 AC-001).

## Implementation Notes

- Migrations aplicadas automaticamente tanto pela API quanto pelo Worker (SDD-002 BR-002) — mesmo padrão já usado em TASK-015.
- Cada classe de teste de API usa uma instância de banco de dados isolada e exclusiva (ADR-009) — não compartilhar arquivo/conexão entre classes de teste.

## Expected Files

- `src/HolidayHub.Api/Program.cs`
- `src/HolidayHub.Api/appsettings.json`
- `tests/HolidayHub.Api.Tests/ApiBootstrapTests.cs`
- `tests/HolidayHub.Api.Tests/HolidayHubWebApplicationFactory.cs` (ou nome equivalente)

## Validation Commands

```
dotnet test tests/HolidayHub.Api.Tests
dotnet build
```

## Acceptance Checklist

- [x] TS-001 implementado e verde
- [x] TS-002 implementado e verde
- [x] build executado com sucesso
- [x] regressão dos testes existentes executada
- [x] nenhum requisito fora do escopo implementado

## Harness Impact

HC-007 (contribui — execução em TASK-033).

## Completion Evidence

- arquivos criados/modificados;
- testes criados: TS-001, TS-002;
- resultado do RED/GREEN;
- resultado da regressão;
- comandos executados;
- commit sugerido.

## Handoff

Conclusão desbloqueia TASK-017 (API: POST /api/holidays).
