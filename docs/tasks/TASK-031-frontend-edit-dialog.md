# TASK-031 — Frontend: Edit Dialog

## Status

VERIFIED

## Objective

Implementar `HolidayEditDialogComponent` (Angular Material Dialog), permitindo editar um feriado existente via `PUT /api/holidays/{id}`.

## Why

Habilita UI-003 (edição via botão/ícone) e é o pré-requisito de UI para a demonstração de HC-001 (precedência de edição manual) em conjunto com o Worker.

## Requirements

UI-003

## SDD References

SDD-005
- BR-007
- AC-008
- AC-009

## ADR References

ADR-007 (Date Representation — formato de exibição), ADR-008 (Frontend Architecture)

## Dependencies

TASK-027, TASK-020

## Scope

- Adicionar um ícone de edição por linha do grid, abrindo `HolidayEditDialogComponent` com os valores atuais pré-preenchidos.
- Ao salvar, chamar `HolidayApiService.update(id, request)`; em sucesso, fechar o diálogo e atualizar a linha correspondente no grid; em falha de validação, exibir o erro no próprio formulário.
- Exibir a data no formato `dd/MM/yyyy` no formulário, convertendo para `yyyy-MM-dd` ao enviar.

## Out of Scope

- Exclusão (TASK-032).
- Criação de novo feriado (fora de escopo do frontend, SDD-005).

## TDD Cycle

### RED

Testes falham porque o diálogo ainda não existe: (a) submeter o formulário com dados válidos deve chamar `HolidayApiService.update` e, em sucesso, fechar o diálogo e refletir os novos valores no grid; (b) uma data `2026-12-25` deve ser exibida como `25/12/2026` no formulário.

### GREEN

Implementar `HolidayEditDialogComponent` com a lógica mínima para os testes passarem.

### REFACTOR

Extrair a conversão de formato de data para um utilitário compartilhado (reutilizável pelo grid, TASK-028, se aplicável).

## Test Scenarios

- **TS-001**
  Given: o diálogo aberto com os dados de um feriado existente.
  When: o usuário edita e submete o formulário com dados válidos, e `HolidayApiService.update` retorna sucesso.
  Then: o diálogo fecha e o grid reflete os novos valores (AC-008).

- **TS-002**
  Given: um feriado com `date="2026-12-25"`.
  When: o formulário de edição é aberto.
  Then: o campo de data exibe `25/12/2026` (AC-009).

## Implementation Notes

- Não existe formulário de criação nesta tela (SDD-005 — fora de escopo).
- `isManuallyModified` não é exibido nem editável pelo usuário (é definido pelo backend).

## Expected Files

- `frontend/holiday-hub-web/src/app/features/holidays/holiday-edit-dialog.component.ts`
- `frontend/holiday-hub-web/src/app/features/holidays/holiday-edit-dialog.component.spec.ts`
- `frontend/holiday-hub-web/src/app/features/holidays/holiday-list.component.ts` (modificado — abertura do diálogo)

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

Conclusão contribui como pré-requisito para TASK-033 (Harness).
