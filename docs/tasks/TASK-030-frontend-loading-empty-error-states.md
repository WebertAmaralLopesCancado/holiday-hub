# TASK-030 — Frontend: Loading, Empty and Error States

## Status

VERIFIED

## Objective

Adicionar os estados de carregamento, vazio e erro à tela de listagem, cobrindo o ciclo de vida completo da requisição ao backend.

## Why

Resolve AQ-012/AQ-013 no nível de UI (empty state) e assegura NFR-005 (funcionamento correto e feedback claro ao usuário) exigido por ADR-008.

## Requirements

NFR-005

## SDD References

SDD-005
- BR-004
- BR-005
- BR-006
- AC-005
- AC-006
- AC-007

## ADR References

ADR-008 (Frontend Architecture)

## Dependencies

TASK-028

## Scope

- Exibir um indicador de carregamento enquanto uma requisição de listagem está em andamento.
- Exibir uma mensagem de estado vazio quando a página atual não contiver registros (tabela vazia ou filtro sem correspondência).
- Exibir uma mensagem de erro quando a requisição de listagem falhar, mantendo o último estado válido carregado (se houver).

## Out of Scope

- Loading/erro específicos de edição/exclusão (TASK-031/032, tratados nesses componentes).
- Qualquer nova chamada de API.

## TDD Cycle

### RED

Testes falham porque os estados ainda não existem: (a) enquanto a chamada a `getPaged` está pendente, um indicador de carregamento deve estar visível; (b) quando `getPaged` retorna `items: []`, uma mensagem de estado vazio deve ser exibida em vez do grid vazio; (c) quando `getPaged` falha, uma mensagem de erro deve ser exibida e os dados anteriormente carregados (se houver) devem permanecer visíveis.

### GREEN

Implementar os três estados com Signals mínimos (`loading`, `error`) para os testes passarem.

### REFACTOR

Consolidar a lógica de tratamento de resposta/erro em um único método, mantendo os testes verdes.

## Test Scenarios

- **TS-001**
  Given: uma chamada a `getPaged` ainda pendente.
  When: o componente renderiza.
  Then: um indicador de carregamento é visível (AC-006).

- **TS-002**
  Given: `getPaged` retorna `{ items: [], totalCount: 0 }`.
  When: a resposta é renderizada.
  Then: uma mensagem de estado vazio é exibida em vez de um grid em branco (AC-005).

- **TS-003**
  Given: uma chamada a `getPaged` que falha (erro simulado).
  When: o erro é capturado.
  Then: uma mensagem de erro é exibida, e os dados previamente carregados (se houver) permanecem visíveis (AC-007).

## Implementation Notes

- Uma única mensagem de estado vazio cobre tanto "sem dados" quanto "filtro sem correspondência" (SDD-005 — decisão deliberada de simplicidade, não uma omissão).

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
- [x] TS-002 implementado e verde
- [x] TS-003 implementado e verde
- [x] build executado com sucesso
- [x] regressão dos testes existentes executada
- [x] nenhum requisito fora do escopo implementado

## Harness Impact

HC-016 (contribui — execução em TASK-033).

## Completion Evidence

- arquivos criados/modificados;
- testes criados: TS-001 a TS-003;
- resultado do RED/GREEN;
- resultado da regressão;
- comandos executados;
- commit sugerido.

## Handoff

Conclusão contribui como pré-requisito para TASK-033 (Harness).
