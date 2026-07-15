# TASK-027 — Frontend: HolidayApiService

## Status

VERIFIED

## Objective

Implementar `HolidayApiService`, encapsulando `HttpClient` para os métodos de listagem paginada/filtrada, edição e exclusão, contra o contrato real da API (SDD-004, já implementado).

## Why

É o único ponto de acesso HTTP do frontend (INT-003), consumido por todos os componentes de UI subsequentes.

## Requirements

UI-001, INT-003

## SDD References

SDD-005
- Design → Serviço HTTP (`HolidayApiService`)
- Data and Contracts → Parâmetros de consulta

## ADR References

ADR-008 (Frontend Architecture)

## Dependencies

TASK-026, TASK-024

## Scope

- Implementar `HolidayApiService` com métodos: `getPaged({ page, pageSize, name?, date? })`, `update(id, request)`, `delete(id)` — sem método de criação (fora de escopo do frontend, SDD-005).
- Construir corretamente os query parameters (`page`, `pageSize`, `name`, `date` apenas quando preenchidos).
- Mapear a resposta (`PagedHolidayResponse`) para o modelo usado pelo frontend.
- Testar com `HttpTestingController` (Angular), sem chamada de rede real.

## Out of Scope

- Qualquer componente de UI (TASK-028 em diante).
- Método de criação (`create`) — intencionalmente fora de escopo (SDD-005).

## TDD Cycle

### RED

Testes falham porque `HolidayApiService` ainda não existe: (a) `getPaged({ page: 2, pageSize: 5 })` deve emitir uma requisição `GET` com os query parameters corretos e mapear a resposta; (b) `getPaged({ page: 1, pageSize: 5, name: "natal" })` deve incluir `name=natal` na URL; (c) `update(1, request)` deve emitir `PUT /api/holidays/1` com o corpo correto; (d) `delete(1)` deve emitir `DELETE /api/holidays/1`.

### GREEN

Implementar `HolidayApiService` com a lógica mínima para os testes passarem.

### REFACTOR

Extrair a construção de `HttpParams` para um método privado reutilizável.

## Test Scenarios

- **TS-001**
  Given: uma chamada a `getPaged({ page: 2, pageSize: 5 })`.
  When: a requisição é interceptada por `HttpTestingController`.
  Then: a URL contém `page=2&pageSize=5`, e a resposta simulada é corretamente mapeada.

- **TS-002**
  Given: uma chamada a `getPaged({ page: 1, pageSize: 5, name: "natal" })`.
  When: a requisição é interceptada.
  Then: a URL contém `name=natal`.

- **TS-003**
  Given: uma chamada a `update(1, { name: "Natal", date: "2026-12-25" })`.
  When: a requisição é interceptada.
  Then: é um `PUT` para `/api/holidays/1` com o corpo correto.

- **TS-004**
  Given: uma chamada a `delete(1)`.
  When: a requisição é interceptada.
  Then: é um `DELETE` para `/api/holidays/1`.

## Implementation Notes

- Nenhum método de criação é exposto (SDD-005 — fora de escopo do frontend).
- Datas trafegam como string `yyyy-MM-dd` (ADR-007); a conversão para exibição `dd/MM/yyyy` é responsabilidade dos componentes (TASK-028/031), não deste serviço.

## Expected Files

- `frontend/holiday-hub-web/src/app/features/holidays/holiday-api.service.ts`
- `frontend/holiday-hub-web/src/app/features/holidays/holiday-api.service.spec.ts`

## Validation Commands

```
ng test
ng build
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

HC-016 (contribui — execução em TASK-033).

## Completion Evidence

- arquivos criados/modificados;
- testes criados: TS-001 a TS-004;
- resultado do RED/GREEN;
- resultado da regressão;
- comandos executados;
- commit sugerido.

## Handoff

Conclusão desbloqueia TASK-028 (Frontend: Holiday grid and pagination).
