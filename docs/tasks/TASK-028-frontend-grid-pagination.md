# TASK-028 — Frontend: Holiday Grid and Pagination

## Status

VERIFIED

## Objective

Renderizar os feriados em um grid (`MatTable`) com paginação de 5 registros por página, consumindo `HolidayApiService`.

## Why

Habilita UI-002 (grid com paginação de 5 registros por página), o núcleo visual da tela principal.

## Requirements

UI-002

## SDD References

SDD-005
- BR-001
- AC-001

## ADR References

ADR-008 (Frontend Architecture)

## Dependencies

TASK-027, TASK-019

## Scope

- Implementar `HolidayListComponent`: ao carregar, chama `HolidayApiService.getPaged({ page: 1, pageSize: 5 })` e renderiza os itens em um `MatTable` (colunas Data, Nome, Tipo).
- Implementar `MatPaginator` fixado em 5 itens por página, disparando nova chamada ao mudar de página.
- Estado local via Angular Signals (página atual, itens, contagem total) — sem store global.

## Out of Scope

- Filtros por nome/data (TASK-029).
- Loading/empty/error states (TASK-030).
- Ações de editar/excluir (TASK-031/032).

## TDD Cycle

### RED

Teste falha porque o grid ainda não renderiza dados: com `HolidayApiService.getPaged` mockado para retornar 5 itens, o componente deve renderizar exatamente 5 linhas.

### GREEN

Implementar o componente e o template mínimos para o teste passar.

### REFACTOR

Extrair a lógica de requisição/atualização de Signals para um método privado claro.

## Test Scenarios

- **TS-001**
  Given: `HolidayApiService.getPaged` mockado retornando uma página com 5 itens e `totalCount: 12`.
  When: o componente é inicializado.
  Then: exatamente 5 linhas são renderizadas no grid (AC-001).

## Implementation Notes

- `pageSize` é sempre `5` (UI-002) — não configurável pelo usuário.
- Paginação é server-side (ADR-006) — o componente apenas repassa `page`/`pageSize` ao serviço.

## Expected Files

- `frontend/holiday-hub-web/src/app/features/holidays/holiday-list.component.ts` (modificado)
- `frontend/holiday-hub-web/src/app/features/holidays/holiday-list.component.html`
- `frontend/holiday-hub-web/src/app/features/holidays/holiday-list.component.spec.ts` (modificado)

## Validation Commands

```
ng test
ng build
```

## Acceptance Checklist

- [x] TS-001 implementado e verde
- [x] build executado com sucesso
- [x] regressão dos testes existentes executada
- [x] nenhum requisito fora do escopo implementado

## Harness Impact

HC-014 (contribui), HC-016 (contribui) — execução em TASK-033.

## Completion Evidence

- arquivos criados/modificados;
- teste criado: TS-001;
- resultado do RED/GREEN;
- resultado da regressão;
- comandos executados;
- commit sugerido.

## Handoff

Conclusão desbloqueia TASK-029 (Frontend: name and date filters) e TASK-030 (Frontend: loading, empty and error states).
