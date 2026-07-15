# TASK-032 — Frontend: Delete Confirmation Flow

## Status

VERIFIED

## Objective

Implementar `ConfirmDialogComponent` e o fluxo de exclusão, exigindo confirmação explícita do usuário antes de chamar `DELETE /api/holidays/{id}`.

## Why

Habilita UI-004 (exclusão via botão/ícone) e resolve AQ-012 (confirmação de exclusão obrigatória), evitando perda acidental de dados durante a demonstração/avaliação.

## Requirements

UI-004

## SDD References

SDD-005
- BR-003
- AC-003
- AC-004

## ADR References

ADR-008 (Frontend Architecture)

## Dependencies

TASK-028, TASK-021

## Scope

- Adicionar um ícone de exclusão por linha do grid, abrindo `ConfirmDialogComponent` (reutilizável).
- Se o usuário cancelar, nenhuma requisição é enviada e a linha permanece no grid.
- Se o usuário confirmar, chamar `HolidayApiService.delete(id)`; em sucesso, remover a linha do grid; em falha, exibir mensagem de erro e manter a linha.

## Out of Scope

- Edição (já concluída em TASK-031).
- Qualquer outra ação destrutiva além da exclusão de feriado.

## TDD Cycle

### RED

Testes falham porque o fluxo ainda não existe: (a) clicar no ícone de exclusão e cancelar o diálogo não deve chamar `HolidayApiService.delete`; (b) clicar no ícone de exclusão e confirmar deve chamar `delete(id)` e, em sucesso, remover a linha do grid.

### GREEN

Implementar `ConfirmDialogComponent` e a lógica de exclusão mínima para os testes passarem.

### REFACTOR

Nenhuma extração adicional necessária.

## Test Scenarios

- **TS-001**
  Given: o usuário clica no ícone de exclusão de uma linha.
  When: o diálogo de confirmação é cancelado.
  Then: nenhuma requisição `DELETE` é enviada e a linha permanece no grid (AC-003).

- **TS-002**
  Given: o mesmo cenário de TS-001.
  When: o diálogo de confirmação é confirmado e `HolidayApiService.delete` retorna sucesso.
  Then: a linha é removida do grid (AC-004).

## Implementation Notes

- Confirmação é responsabilidade exclusiva do frontend — nenhum novo endpoint de exclusão em duas fases é necessário no backend (SDD-005).

## Expected Files

- `frontend/holiday-hub-web/src/app/shared/confirm-dialog.component.ts`
- `frontend/holiday-hub-web/src/app/shared/confirm-dialog.component.spec.ts`
- `frontend/holiday-hub-web/src/app/features/holidays/holiday-list.component.ts` (modificado — abertura do diálogo e remoção da linha)

## Validation Commands

```
ng test
ng build
```

## Acceptance Checklist

- [x] TS-001 implementado e verde
- [x] TS-002 implementado e verde
- [x] build executado com sucesso
- [x] regressão dos testes existentes executada
- [x] nenhum requisito fora do escopo implementado

## Harness Impact

HC-016 (contribui — execução em TASK-033).

## Completion Evidence

- arquivos criados/modificados;
- testes criados: TS-001, TS-002;
- resultado do RED/GREEN;
- resultado da regressão;
- comandos executados;
- commit sugerido.

## Handoff

Conclusão desbloqueia TASK-033 (Harness: consolidated execution of HC-001 to HC-019), em conjunto com TASK-022, TASK-025, TASK-029, TASK-030, TASK-031.
