# TASK-003 — Application: Ports and Query/Result DTOs

## Status

VERIFIED

## Objective

Definir, em `HolidayHub.Application`, as interfaces `IHolidayRepository` e `IExternalHolidayApiClient`, e os objetos de consulta/resultado (`HolidayQuery`, `PagedResult<Holiday>`), sem nenhuma implementação concreta.

## Why

Estas são as portas (ADR-001, Dependency Inversion) que desacoplam Application de Infrastructure. Toda TASK de serviço de aplicação (TASK-004 a TASK-008) depende destas interfaces; toda TASK de Infrastructure (TASK-009 em diante) as implementa.

## Requirements

FR-001, FR-002, FR-003, FR-004, FR-005, DATA-002, NFR-007

## SDD References

SDD-001
- Data and Contracts → `HolidayQuery`, `PagedResult<Holiday>`, `IHolidayRepository`
- Components

## ADR References

ADR-001 (Solution Architecture and Project Boundaries), ADR-003 (Persistence Strategy), ADR-004 (Holiday Identity and Synchronization Strategy — Architecture Review), ADR-005 (Worker Execution and External API Integration — Architecture Review)

## Dependencies

TASK-001, TASK-002

## Scope

- Definir `IHolidayRepository` com: `GetByIdAsync`, `GetByNaturalKeyAsync`, `GetPagedAsync`, `AddAsync`, `UpdateAsync`, `DeleteAsync` (assinaturas conforme SDD-001).
- Definir `IExternalHolidayApiClient` com um único método que recebe `syncYear` (int) explícito e retorna a lista de feriados já resolvidos (com `Date` completa) para aquele ano — nome e DTO de retorno definidos nesta TASK de forma consistente com SDD-001/SDD-003 (ex.: `GetResolvedHolidaysAsync(int syncYear, CancellationToken ct)` retornando um DTO simples com `Name`, `Date`, `Description`, `Legislation`, `Type`).
- Definir `HolidayQuery` (Page, PageSize, NameFilter, DateFilter) e `PagedResult<Holiday>` (Items, TotalCount, Page, PageSize).
- Nenhuma implementação concreta destas interfaces nesta TASK.

## Out of Scope

- Implementação de `HolidayRepository`/EF Core (TASK-009/010).
- Implementação de `ExternalHolidayApiClient`/HTTP (TASK-012 a TASK-014).
- Qualquer serviço de aplicação que consuma estas portas (TASK-004 em diante).

## TDD Cycle

### RED

Não há comportamento de negócio a testar em uma interface pura. O "RED" é a ausência de compilação de qualquer código que dependa dessas portas.

### GREEN

As interfaces e DTOs compilam; um teste de compilação/estrutura mínimo garante que um fake simples (definido apenas para o teste) consegue implementar `IHolidayRepository` e `IExternalHolidayApiClient` sem erros — provando que os contratos são implementáveis e coerentes com SDD-001.

### REFACTOR

Não aplicável (sem lógica). Ajustar nomes/assinaturas apenas se necessário para clareza, mantendo fidelidade a SDD-001/SDD-003.

## Test Scenarios

- **TS-001**
  Given: as interfaces `IHolidayRepository` e `IExternalHolidayApiClient` definidas.
  When: uma classe fake mínima implementa ambas as interfaces (usada apenas para este teste estrutural).
  Then: o projeto compila sem erros e a instância do fake é atribuível aos tipos de interface.

## Implementation Notes

- `IExternalHolidayApiClient` recebe `syncYear` explicitamente (ADR-004/ADR-005, Architecture Review) — nunca deve inferir o ano internamente.
- `HolidayQuery.PageSize` di default `5` (UI-002) é responsabilidade de quem constrói o objeto (API, TASK-019), não desta TASK.
- Não implementar Generic Repository — `IHolidayRepository` é específico para `Holiday` (ADR-003).

## Expected Files

- `src/HolidayHub.Application/Abstractions/IHolidayRepository.cs`
- `src/HolidayHub.Application/Abstractions/IExternalHolidayApiClient.cs`
- `src/HolidayHub.Application/Queries/HolidayQuery.cs`
- `src/HolidayHub.Application/Queries/PagedResult.cs`
- `tests/HolidayHub.Application.Tests/PortsStructureTests.cs`

## Validation Commands

```
dotnet build
dotnet test tests/HolidayHub.Application.Tests
```

## Acceptance Checklist

- [x] TS-001 implementado e verde
- [x] build executado com sucesso
- [x] regressão dos testes existentes executada
- [x] nenhum requisito fora do escopo implementado

## Harness Impact

None.

## Completion Evidence

- arquivos criados (interfaces/DTOs/teste estrutural);
- arquivos modificados: nenhum;
- teste criado: TS-001;
- resultado do RED/GREEN;
- resultado da regressão;
- comandos executados;
- commit sugerido.

## Handoff

Conclusão desbloqueia TASK-004 (Application: HolidayService.CreateAsync).
