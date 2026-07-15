# TASK-020 — API: PUT /api/holidays/{id}

## Status

VERIFIED

## Objective

Expor a edição de um feriado via `PUT /api/holidays/{id}`, refletindo `isManuallyModified: true` na resposta.

## Why

Habilita FR-003 (edição) e é o endpoint que o frontend (TASK-031) e o Harness (HC-010) usarão para provar a precedência de edição manual (HC-001) em conjunto com o Worker.

## Requirements

FR-003

## SDD References

SDD-004
- BR-008
- BR-010
- AC-008

## ADR References

ADR-006 (Application Flow and API Contract Strategy)

## Dependencies

TASK-019

## Scope

- Implementar `PUT /api/holidays/{id}` recebendo `UpdateHolidayRequest`, chamando `IHolidayService.UpdateAsync`.
- Sucesso: `200 OK` com `HolidayResponse` refletindo `isManuallyModified: true`.
- Não encontrado: `404 Not Found`.
- Validação falha: `400 Bad Request`.

## Out of Scope

- `DELETE` (TASK-021).
- Confirmação de UI (frontend, TASK-031/032).

## TDD Cycle

### RED

Testes de integração falham porque o endpoint ainda não existe: (a) `PUT` de um feriado existente com dados válidos retorna `200` com `isManuallyModified: true`; (b) `PUT` de um Id inexistente retorna `404`; (c) `PUT` com `name` vazio retorna `400`.

### GREEN

Implementar o endpoint mínimo para os testes passarem.

### REFACTOR

Reutilizar o mapeamento de contratos já existente de TASK-017/018.

## Test Scenarios

- **TS-001**
  Given: um feriado existente criado via `POST`.
  When: `PUT /api/holidays/{id}` é chamado com dados válidos.
  Then: a resposta é `200 OK` com `isManuallyModified: true` (AC-008).

- **TS-002**
  Given: um `id` inexistente.
  When: `PUT /api/holidays/{id}` é chamado.
  Then: a resposta é `404 Not Found`.

- **TS-003**
  Given: um feriado existente.
  When: `PUT /api/holidays/{id}` é chamado com `name=""`.
  Then: a resposta é `400 Bad Request`.

## Implementation Notes

- `IsManuallyModified` é definido `true` pela Application (TASK-006) — o endpoint apenas repassa a chamada e reflete o resultado.

## Expected Files

- `src/HolidayHub.Api/Controllers/HolidaysController.cs` (modificado)
- `src/HolidayHub.Api/Contracts/UpdateHolidayRequest.cs`
- `tests/HolidayHub.Api.Tests/HolidaysUpdateEndpointTests.cs`

## Validation Commands

```
dotnet test tests/HolidayHub.Api.Tests
dotnet build
```

## Acceptance Checklist

- [x] TS-001 implementado e verde
- [x] TS-002 implementado e verde
- [x] TS-003 implementado e verde
- [x] build executado com sucesso
- [x] regressão dos testes existentes executada
- [x] nenhum requisito fora do escopo implementado

## Harness Impact

HC-010 (execução em TASK-033).

## Completion Evidence

- arquivos criados/modificados;
- testes criados: TS-001 a TS-003;
- resultado do RED/GREEN;
- resultado da regressão;
- comandos executados;
- commit sugerido.

## Handoff

Conclusão desbloqueia TASK-021 (API: DELETE /api/holidays/{id}).
