# TASK-026 — Frontend: Angular Workspace Bootstrap

## Status

BLOCKED

## Objective

Configurar o workspace Angular (`frontend/holiday-hub-web`) com standalone components, roteamento para `/holidays` e Angular Material instalado, sem nenhuma feature implementada.

## Why

É a fundação estrutural sobre a qual `HolidayApiService` (TASK-027) e os componentes de UI (TASK-028 em diante) serão construídos, materializando ADR-008.

## Requirements

UI-001

## SDD References

SDD-005
- Design → Tela principal (estrutura de rota)

## ADR References

ADR-008 (Frontend Architecture)

## Dependencies

TASK-001

## Scope

- Configurar standalone components (sem NgModules) no workspace já criado em TASK-001.
- Instalar e configurar Angular Material.
- Configurar a rota `/holidays` apontando para um componente placeholder (`HolidayListComponent` vazio, sem lógica).
- Adicionar um teste trivial confirmando que a aplicação inicializa e a rota `/holidays` renderiza o componente placeholder.

## Out of Scope

- `HolidayApiService` (TASK-027).
- Qualquer lógica de grid, filtro, edição ou exclusão (TASKs seguintes).

## TDD Cycle

### RED

Teste falha porque a rota/componente ainda não existem: navegar para `/holidays` deve renderizar o componente `HolidayListComponent`.

### GREEN

Configurar o roteamento e o componente placeholder mínimo para o teste passar.

### REFACTOR

Nenhuma extração necessária nesta TASK.

## Test Scenarios

- **TS-001**
  Given: a aplicação Angular configurada com a rota `/holidays`.
  When: a rota é ativada.
  Then: `HolidayListComponent` é renderizado (mesmo que vazio).

## Implementation Notes

- Standalone components, sem NgModules (ADR-008).
- Angular Material instalado nesta TASK, mas sem nenhum componente de UI de feature ainda utilizado.

## Expected Files

- `frontend/holiday-hub-web/src/app/app.routes.ts`
- `frontend/holiday-hub-web/src/app/features/holidays/holiday-list.component.ts`
- `frontend/holiday-hub-web/src/app/features/holidays/holiday-list.component.spec.ts`

## Validation Commands

```
ng test
ng build
```
(executados dentro de `frontend/holiday-hub-web`)

## Acceptance Checklist

- [ ] TS-001 implementado e verde
- [ ] build executado com sucesso
- [ ] regressão dos testes existentes executada
- [ ] nenhum requisito fora do escopo implementado

## Harness Impact

HC-015 (contribui — execução em TASK-033).

## Completion Evidence

- arquivos criados/modificados;
- teste criado: TS-001;
- resultado do RED/GREEN;
- resultado da regressão;
- comandos executados;
- commit sugerido.

## Handoff

Conclusão desbloqueia TASK-027 (Frontend: HolidayApiService), condicionada também à conclusão de TASK-024.
