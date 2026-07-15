# TASK-029 — Frontend: Name and Date Filters

## Status

VERIFIED

## Objective

Adicionar os campos de filtro por nome e por data à tela de listagem, repassando-os ao backend e resetando a paginação para a página 1 a cada alteração.

## Why

Habilita UI-005 (filtro por nome) e UI-006 (filtro por data).

## Requirements

UI-005, UI-006

## SDD References

SDD-005
- BR-002
- AC-002

## ADR References

ADR-006 (Application Flow and API Contract Strategy), ADR-008 (Frontend Architecture)

## Dependencies

TASK-028

## Scope

- Adicionar campo de texto para nome e um seletor de data à barra de filtros de `HolidayListComponent`.
- Ao alterar qualquer filtro, resetar a página para 1 e chamar `HolidayApiService.getPaged` com os novos parâmetros.

## Out of Scope

- Loading/empty/error states (TASK-030).
- Edição/exclusão (TASK-031/032).

## TDD Cycle

### RED

Teste falha porque os filtros ainda não existem: alterar o campo de nome deve disparar uma nova chamada a `getPaged` com `page: 1` e o novo `name`.

### GREEN

Implementar os campos de filtro e a lógica de reset de página mínima para o teste passar.

### REFACTOR

Nenhuma extração adicional necessária.

## Test Scenarios

- **TS-001**
  Given: o componente exibindo a página 2 de resultados.
  When: o usuário digita um valor no filtro de nome.
  Then: uma nova chamada a `getPaged` é feita com `page: 1` e o `name` informado (AC-002).

## Implementation Notes

- Filtro por nome/data são repassados ao backend como estão (server-side, ADR-006) — nenhuma filtragem é feita localmente sobre os dados já carregados.
- Data do filtro trafega como `yyyy-MM-dd` (ADR-007).

## Expected Files

- `frontend/holiday-hub-web/src/app/features/holidays/holiday-list.component.ts` (modificado)
- `frontend/holiday-hub-web/src/app/features/holidays/holiday-list.component.html` (modificado)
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

HC-012 (contribui), HC-013 (contribui), HC-016 (contribui) — execução em TASK-033.

## Completion Evidence

- arquivos criados/modificados;
- teste criado: TS-001;
- resultado do RED/GREEN;
- resultado da regressão;
- comandos executados;
- commit sugerido.

## Handoff

Conclusão contribui como pré-requisito para TASK-033 (Harness).
