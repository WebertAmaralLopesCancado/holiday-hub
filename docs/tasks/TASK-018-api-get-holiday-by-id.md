# TASK-018 — API: GET /api/holidays/{id}

## Status

VERIFIED

## Objective

Expor a consulta de um feriado por Id via `GET /api/holidays/{id}`, incluindo o status code de não encontrado.

## Why

Completa a leitura individual necessária para FR-002 e para o `Location` retornado por `POST` (TASK-017) ser um recurso navegável de fato.

## Requirements

FR-002

## SDD References

SDD-004
- BR-008
- AC-007

## ADR References

ADR-006 (Application Flow and API Contract Strategy)

## Dependencies

TASK-017

## Scope

- Implementar `GET /api/holidays/{id}` chamando `IHolidayService.GetByIdAsync`.
- Sucesso: `200 OK` com `HolidayResponse`.
- Não encontrado: `404 Not Found`.

## Out of Scope

- Listagem paginada (TASK-019).
- `PUT`/`DELETE` (TASKs seguintes).

## TDD Cycle

### RED

Testes de integração falham porque o endpoint ainda não existe: (a) `GET` de um Id existente (criado via `POST` no mesmo teste) retorna `200` com os dados corretos; (b) `GET` de um Id inexistente retorna `404`.

### GREEN

Implementar o endpoint mínimo para os testes passarem, reutilizando o mapeamento de `HolidayResponse` de TASK-017.

### REFACTOR

Nenhuma extração adicional necessária.

## Test Scenarios

- **TS-001**
  Given: um feriado criado via `POST /api/holidays`.
  When: `GET /api/holidays/{id}` é chamado com o `id` retornado.
  Then: a resposta é `200 OK` com os dados do feriado criado.

- **TS-002**
  Given: um `id` que não corresponde a nenhum registro.
  When: `GET /api/holidays/{id}` é chamado.
  Then: a resposta é `404 Not Found` (AC-007).

## Implementation Notes

- Reutilizar o mapeamento `Holiday`→`HolidayResponse` já criado em TASK-017.

## Expected Files

- `src/HolidayHub.Api/Controllers/HolidaysController.cs` (modificado)
- `tests/HolidayHub.Api.Tests/HolidaysGetByIdEndpointTests.cs`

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

HC-009 (execução em TASK-033).

## Completion Evidence

- arquivos criados/modificados;
- testes criados: TS-001, TS-002;
- resultado do RED/GREEN;
- resultado da regressão;
- comandos executados;
- commit sugerido.

## Handoff

Conclusão desbloqueia TASK-019 (API: GET /api/holidays com paginação e filtros).
