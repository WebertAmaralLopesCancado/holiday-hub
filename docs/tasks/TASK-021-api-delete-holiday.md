# TASK-021 — API: DELETE /api/holidays/{id}

## Status

VERIFIED

## Objective

Expor a exclusão de um feriado via `DELETE /api/holidays/{id}`, completando o CRUD HTTP.

## Why

Habilita FR-004 (exclusão) e conclui o conjunto completo de endpoints CRUD (AQ-001 resolvido por ADR-006).

## Requirements

FR-004

## SDD References

SDD-004
- BR-008
- AC-009

## ADR References

ADR-006 (Application Flow and API Contract Strategy)

## Dependencies

TASK-020

## Scope

- Implementar `DELETE /api/holidays/{id}` chamando `IHolidayService.DeleteAsync`.
- Sucesso: `204 No Content`.
- Não encontrado: `404 Not Found`.

## Out of Scope

- Confirmação de UI (frontend, TASK-032).
- Swagger (TASK-022).

## TDD Cycle

### RED

Testes de integração falham porque o endpoint ainda não existe: (a) `DELETE` de um feriado existente retorna `204`, e um `GET` subsequente para o mesmo Id retorna `404`; (b) `DELETE` de um Id inexistente retorna `404`.

### GREEN

Implementar o endpoint mínimo para os testes passarem.

### REFACTOR

Nenhuma extração adicional necessária.

## Test Scenarios

- **TS-001**
  Given: um feriado existente criado via `POST`.
  When: `DELETE /api/holidays/{id}` é chamado.
  Then: a resposta é `204 No Content`, e um `GET /api/holidays/{id}` subsequente retorna `404` (AC-009).

- **TS-002**
  Given: um `id` inexistente.
  When: `DELETE /api/holidays/{id}` é chamado.
  Then: a resposta é `404 Not Found`.

## Implementation Notes

- Exclusão é física (SDD-001 BR-007) — sem soft-delete.

## Expected Files

- `src/HolidayHub.Api/Controllers/HolidaysController.cs` (modificado)
- `tests/HolidayHub.Api.Tests/HolidaysDeleteEndpointTests.cs`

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

HC-011 (execução em TASK-033).

## Completion Evidence

- arquivos criados/modificados;
- testes criados: TS-001, TS-002;
- resultado do RED/GREEN;
- resultado da regressão;
- comandos executados;
- commit sugerido.

## Handoff

Conclusão desbloqueia TASK-022 (API: OpenAPI/Swagger documentation) e TASK-023 (Observability: global exception handling and Problem Details).
