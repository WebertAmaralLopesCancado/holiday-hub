# TASK-006 — Application: HolidayService.UpdateAsync

## Status

VERIFIED

## Objective

Implementar `IHolidayService.UpdateAsync`, garantindo que toda edição manual marque o registro como `IsManuallyModified = true`.

## Why

Habilita FR-003 (edição) e estabelece a proteção que impedirá a sincronização automática de sobrescrever edições manuais (verificada em TASK-008).

## Requirements

FR-003

## SDD References

SDD-001
- BR-001
- BR-004
- AC-003

## ADR References

ADR-004 (Holiday Identity and Synchronization Strategy)

## Dependencies

TASK-005

## Scope

- Implementar `UpdateAsync(int id, string name, DateOnly date, string? description, string? legislation, string? type, CancellationToken ct)`: busca o registro por Id via `IHolidayRepository.GetByIdAsync`; falha com "não encontrado" se ausente; valida `name`/`date` (BR-001); aplica as alterações e define `IsManuallyModified = true` **sempre**, independentemente do valor anterior (BR-004); persiste via `UpdateAsync`.

## Out of Scope

- `DeleteAsync`, `SynchronizeAsync` (TASKs seguintes).
- Verificação de colisão de chave natural na edição (não exigida por nenhuma BR desta operação — a edição altera um registro existente pelo seu Id técnico, não cria um novo).

## TDD Cycle

### RED

Testes falham porque `UpdateAsync` ainda não existe: (a) atualizar um Id inexistente falha com "não encontrado" e não chama `IHolidayRepository.UpdateAsync`; (b) atualizar com `Name` vazio falha com erro de validação; (c) atualizar um registro existente com `IsManuallyModified=false` resulta em `IsManuallyModified=true` no objeto persistido.

### GREEN

Implementar `UpdateAsync` com a lógica mínima descrita no Scope.

### REFACTOR

Reutilizar a validação de `Name`/`Date` extraída em TASK-004, mantendo os testes verdes.

## Test Scenarios

- **TS-001**
  Given: um fake de `IHolidayRepository` sem registro para `Id=99`.
  When: `UpdateAsync(99, ...)` é chamado.
  Then: a operação falha com "não encontrado" e `UpdateAsync` do repositório não é chamado.

- **TS-002**
  Given: um `Holiday` existente no fake com `Id=1`.
  When: `UpdateAsync(1, name: "", ...)` é chamado.
  Then: a operação falha com erro de validação e o repositório não é chamado para persistir.

- **TS-003**
  Given: um `Holiday` existente no fake com `Id=1` e `IsManuallyModified=false`.
  When: `UpdateAsync(1, name: "Natal", date: 2026-12-25, ...)` é chamado com sucesso.
  Then: `IHolidayRepository.UpdateAsync` é chamado com um `Holiday` cujo `IsManuallyModified` é `true` (AC-003).

## Implementation Notes

- `IsManuallyModified` é definido `true` incondicionalmente por esta operação (BR-004) — não há caminho de código que preserve `false` após uma edição manual bem-sucedida.

## Expected Files

- `src/HolidayHub.Application/Services/HolidayService.cs` (modificado)
- `tests/HolidayHub.Application.Tests/HolidayServiceUpdateTests.cs`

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

HC-001 (contribui — pré-requisito para provar precedência de edição manual; execução em TASK-033), HC-010 (contribui).

## Completion Evidence

- arquivos criados/modificados;
- testes criados: TS-001 a TS-003;
- resultado do RED/GREEN;
- resultado da regressão;
- comandos executados;
- commit sugerido.

## Handoff

Conclusão desbloqueia TASK-007 (Application: HolidayService.DeleteAsync).
