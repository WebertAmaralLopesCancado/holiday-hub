# TASK-026 — Frontend: Angular Workspace Bootstrap

## Status

VERIFIED

## Objective

Criar o workspace Angular (`frontend/holiday-hub-web`) do zero e configurá-lo com standalone components, roteamento para `/holidays` e Angular Material instalado, sem nenhuma feature implementada.

## Why

É a fundação estrutural sobre a qual `HolidayApiService` (TASK-027) e os componentes de UI (TASK-028 em diante) serão construídos, materializando ADR-008. É a **única** TASK responsável pelo bootstrap do workspace Angular (`package.json`, `angular.json`, ferramentas de build/teste do Angular CLI) — TASK-001 é exclusivamente .NET e não cria nenhum artefato de frontend.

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

- Criar o workspace Angular `frontend/holiday-hub-web` via Angular CLI (`ng new`), na versão estável definida pela baseline (ADR-008), incluindo `package.json`, `angular.json` e a instalação de dependências (`npm install`).
- Configurar standalone components (sem NgModules).
- Instalar e configurar Angular Material.
- Configurar a rota `/holidays` apontando para um componente placeholder (`HolidayListComponent` vazio, sem lógica).
- Configurar o framework de testes padrão do Angular CLI (ex.: Karma/Jasmine ou o padrão vigente da versão utilizada).
- Adicionar um teste trivial confirmando que a aplicação inicializa e a rota `/holidays` renderiza o componente placeholder.

## Out of Scope

- `HolidayApiService` (TASK-027).
- Qualquer lógica de grid, filtro, edição ou exclusão (TASKs seguintes).
- Qualquer artefato .NET — esta TASK não toca `HolidayHub.sln` nem nenhum `.csproj` (já concluído em TASK-001).

## TDD Cycle

### RED

O "RED" desta TASK é a ausência do workspace Angular: antes da TASK, `frontend/holiday-hub-web` não existe, portanto `npm install`, `ng build` e `ng test` não podem ser executados. Adicionalmente, um teste falha porque a rota/componente ainda não existem: navegar para `/holidays` deve renderizar o componente `HolidayListComponent`.

### GREEN

Criar o workspace via `ng new`, instalar Angular Material, configurar o roteamento e o componente placeholder mínimo para que `ng build` conclua com sucesso e o teste de rota passe.

### REFACTOR

Nenhuma extração necessária nesta TASK.

## Test Scenarios

- **TS-001**
  Given: o Angular CLI disponível no ambiente.
  When: o workspace `frontend/holiday-hub-web` é criado (`ng new`) e suas dependências instaladas (`npm install`).
  Then: o workspace existe com a estrutura padrão do Angular CLI, sem erros de instalação.

- **TS-002**
  Given: o workspace criado.
  When: `ng build` é executado.
  Then: o build é concluído sem erros.

- **TS-003**
  Given: a aplicação Angular configurada com a rota `/holidays`.
  When: a rota é ativada.
  Then: `HolidayListComponent` é renderizado (mesmo que vazio).

Nota sobre TS-001/TS-002: são validações estruturais/scaffolding (criação e build do workspace), não regras de negócio — necessárias porque, diferentemente do backend (TASK-001), o workspace Angular ainda não existe em nenhuma TASK anterior.

## Implementation Notes

- Standalone components, sem NgModules (ADR-008).
- Angular Material instalado nesta TASK, mas sem nenhum componente de UI de feature ainda utilizado.
- Versão do Angular: a mais recente estável disponível no momento da implementação (ADR-008) — não fixar uma versão específica nesta especificação além de "estável".

## Expected Files

- `frontend/holiday-hub-web/package.json`
- `frontend/holiday-hub-web/angular.json`
- `frontend/holiday-hub-web/src/app/app.routes.ts`
- `frontend/holiday-hub-web/src/app/features/holidays/holiday-list.component.ts`
- `frontend/holiday-hub-web/src/app/features/holidays/holiday-list.component.spec.ts`

## Validation Commands

```
npm install
ng build
ng test
```
(executados dentro de `frontend/holiday-hub-web`)

## Acceptance Checklist

- [x] TS-001 implementado e verde
- [x] TS-002 implementado e verde
- [x] TS-003 implementado e verde
- [x] build executado com sucesso
- [x] regressão dos testes existentes executada
- [x] nenhum requisito fora do escopo implementado
- [x] nenhum artefato .NET foi modificado por esta TASK

## Harness Impact

HC-015 (build do frontend concluído com sucesso — contribui, execução em TASK-033), HC-016 (suíte de testes do frontend passa — contribui, execução em TASK-033).

## Completion Evidence

- arquivos criados/modificados;
- testes criados: TS-001 a TS-003;
- resultado do RED/GREEN;
- resultado da regressão;
- comandos executados;
- commit sugerido.

## Handoff

Conclusão desbloqueia TASK-027 (Frontend: HolidayApiService), condicionada também à conclusão de TASK-024.
