# TASK-019 — API: GET /api/holidays (Pagination and Filters)

## Status

VERIFIED

## Objective

Expor a listagem paginada e filtrável de feriados via `GET /api/holidays`, com paginação padrão de 5 registros por página e filtros de nome/data server-side.

## Why

Habilita UI-002 (grid paginado), UI-005 (filtro por nome) e UI-006 (filtro por data) a partir do backend, conforme decidido em ADR-006 (paginação/filtro server-side).

## Requirements

FR-002, UI-002, UI-005, UI-006, NFR-006

## SDD References

SDD-004
- BR-001
- BR-002
- BR-003
- BR-004
- BR-005
- AC-003
- AC-004
- AC-005
- AC-006

## ADR References

ADR-006 (Application Flow and API Contract Strategy)

## Dependencies

TASK-018

## Scope

- Implementar `GET /api/holidays` com query parameters `page` (default `1`), `pageSize` (default `5`, capado em `50`), `name` (opcional), `date` (opcional, `yyyy-MM-dd`).
- Construir `HolidayQuery` a partir dos parâmetros e chamar `IHolidayService.GetPagedAsync`.
- Retornar `200 OK` com `PagedHolidayResponse` (`items`, `totalCount`, `page`, `pageSize`) mesmo quando vazio (`items: []`, `totalCount: 0`) — nunca `404`.
- Validar `page < 1` e `date` em formato inválido, retornando `400 Bad Request`.

## Out of Scope

- `PUT`/`DELETE` (TASKs seguintes).
- Qualquer lógica de paginação/filtro no frontend (o frontend apenas repassa parâmetros, TASK-028/029).

## TDD Cycle

### RED

Testes de integração falham porque o endpoint ainda não existe: (a) com a tabela vazia, `GET /api/holidays` retorna `200` com `items: []`, `totalCount: 0`; (b) com 12 registros persistidos, `GET /api/holidays?page=2` (sem `pageSize`) retorna exatamente 5 itens e `totalCount: 12`; (c) `GET /api/holidays?name=natal` retorna apenas os registros cujo nome contém "natal" (case-insensitive); (d) `GET /api/holidays?date=2026-12-25` retorna apenas o registro com essa data exata.

### GREEN

Implementar o endpoint com a lógica mínima de construção de `HolidayQuery` e mapeamento de `PagedResult<Holiday>` para `PagedHolidayResponse`.

### REFACTOR

Extrair a validação/normalização de query parameters (`page`, `pageSize`, `date`) para um método reutilizável.

## Test Scenarios

- **TS-001**
  Given: a tabela `Holidays` vazia.
  When: `GET /api/holidays` é chamado.
  Then: a resposta é `200 OK` com `items: []` e `totalCount: 0` (AC-003).

- **TS-002**
  Given: 12 feriados persistidos.
  When: `GET /api/holidays?page=2` é chamado.
  Then: a resposta contém exatamente 5 itens e `totalCount: 12` (AC-004).

- **TS-003**
  Given: um feriado persistido com `name="Natal"`.
  When: `GET /api/holidays?name=natal` é chamado.
  Then: a resposta inclui esse feriado (AC-005).

- **TS-004**
  Given: um feriado persistido com `date=2026-12-25` entre outros.
  When: `GET /api/holidays?date=2026-12-25` é chamado.
  Then: a resposta inclui exatamente esse feriado (AC-006).

## Implementation Notes

- Paginação e filtros são executados no banco de dados via `IHolidayRepository.GetPagedAsync` (TASK-010) — o endpoint apenas traduz query parameters para `HolidayQuery`.
- `pageSize` default `5` (UI-002), capado em `50` (SDD-004 BR-002) — não rejeitar valores acima do máximo, apenas limitar.

## Expected Files

- `src/HolidayHub.Api/Controllers/HolidaysController.cs` (modificado)
- `src/HolidayHub.Api/Contracts/PagedHolidayResponse.cs`
- `tests/HolidayHub.Api.Tests/HolidaysListEndpointTests.cs`

## Validation Commands

```
dotnet test tests/HolidayHub.Api.Tests
dotnet build
```

## Acceptance Checklist

- [x] TS-001 implementado e verde
- [x] TS-002 implementado e verde
- [x] TS-003 implementado e verde
- [x] TS-004 implementado e verde
- [x] build executado com sucesso
- [x] regressão dos testes existentes executada
- [x] nenhum requisito fora do escopo implementado

## Harness Impact

HC-012, HC-013, HC-014 (execução em TASK-033).

## Completion Evidence

- arquivos criados/modificados;
- testes criados: TS-001 a TS-004;
- resultado do RED/GREEN;
- resultado da regressão;
- comandos executados;
- commit sugerido.

## Handoff

Conclusão desbloqueia TASK-020 (API: PUT /api/holidays/{id}).
