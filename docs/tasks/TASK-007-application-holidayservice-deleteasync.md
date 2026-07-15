# TASK-007 — Application: HolidayService.DeleteAsync

## Status

VERIFIED

## Objective

Implementar `IHolidayService.DeleteAsync`, garantindo exclusão física (sem soft-delete) e tratamento de Id inexistente.

## Why

Habilita FR-004 (exclusão) e completa o conjunto de operações de CRUD manual da Application, que a API (TASK-021) e o frontend (TASK-032) irão expor/consumir.

## Requirements

FR-004

## SDD References

SDD-001
- BR-007
- AC-007

## ADR References

ADR-006 (Application Flow and API Contract Strategy)

## Dependencies

TASK-006

## Scope

- Implementar `DeleteAsync(int id, CancellationToken ct)`: busca o registro por Id via `IHolidayRepository.GetByIdAsync`; falha com "não encontrado" se ausente; caso exista, remove permanentemente via `IHolidayRepository.DeleteAsync` (BR-007, sem soft-delete).

## Out of Scope

- `SynchronizeAsync` (TASK-008).
- Qualquer confirmação de UI (isso é responsabilidade do frontend, TASK-032).

## TDD Cycle

### RED

Testes falham porque `DeleteAsync` ainda não existe: (a) excluir um Id inexistente falha com "não encontrado" e não chama `IHolidayRepository.DeleteAsync`; (b) excluir um Id existente chama `IHolidayRepository.DeleteAsync` exatamente uma vez com o registro correto; (c) uma consulta subsequente por esse Id (no mesmo fake, simulando o estado pós-exclusão) retorna "não encontrado".

### GREEN

Implementar `DeleteAsync` com a lógica mínima descrita no Scope.

### REFACTOR

Nenhuma extração adicional necessária.

## Test Scenarios

- **TS-001**
  Given: um fake de `IHolidayRepository` sem registro para `Id=99`.
  When: `DeleteAsync(99, ct)` é chamado.
  Then: a operação falha com "não encontrado" e `DeleteAsync` do repositório não é chamado.

- **TS-002**
  Given: um `Holiday` existente no fake com `Id=1`.
  When: `DeleteAsync(1, ct)` é chamado.
  Then: `IHolidayRepository.DeleteAsync` é chamado exatamente uma vez com esse registro.

- **TS-003**
  Given: o mesmo cenário de TS-002, com o fake configurado para remover o registro de seu estado interno após `DeleteAsync`.
  When: `GetByIdAsync(1, ct)` é chamado em seguida.
  Then: o retorno é "não encontrado" (AC-007).

## Implementation Notes

- Exclusão é sempre física (BR-007) — não implementar nenhum campo ou lógica de exclusão lógica/soft-delete.

## Expected Files

- `src/HolidayHub.Application/Services/HolidayService.cs` (modificado)
- `tests/HolidayHub.Application.Tests/HolidayServiceDeleteTests.cs`

## Validation Commands

```
dotnet test tests/HolidayHub.Application.Tests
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

HC-011 (contribui — execução em TASK-033).

## Completion Evidence

- arquivos criados/modificados;
- testes criados: TS-001 a TS-003;
- resultado do RED/GREEN;
- resultado da regressão;
- comandos executados;
- commit sugerido.

## Handoff

Conclusão desbloqueia TASK-008 (Application: HolidaySynchronizationService.SynchronizeAsync).
