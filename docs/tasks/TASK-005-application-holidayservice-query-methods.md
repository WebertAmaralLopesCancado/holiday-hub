# TASK-005 — Application: HolidayService GetByIdAsync and GetPagedAsync

## Status

VERIFIED

## Objective

Implementar as operações de consulta de `IHolidayService`: obter por Id e obter página filtrada/ordenada.

## Why

Habilita FR-002 (consulta) e fornece a base de leitura que os filtros de nome/data (UI-005/UI-006) e a paginação (UI-002) exigirão na API (TASK-019).

## Requirements

FR-002, UI-002, UI-005, UI-006

## SDD References

SDD-001
- BR-008
- BR-009
- BR-010
- AC-008
- AC-009

## ADR References

ADR-006 (Application Flow and API Contract Strategy)

## Dependencies

TASK-004

## Scope

- Implementar `GetByIdAsync(int id, CancellationToken ct)`: delega a `IHolidayRepository.GetByIdAsync`, retornando "não encontrado" quando ausente.
- Implementar `GetPagedAsync(HolidayQuery query, CancellationToken ct)`: delega a `IHolidayRepository.GetPagedAsync`, garantindo (via teste) que a ordenação determinística (Date ascendente, Name ascendente em empate — BR-008), o filtro de nome case-insensitive/contains (BR-009) e o filtro de data exata (BR-010) sejam respeitados pelo contrato retornado pelo fake de repositório nos testes desta camada (a implementação real da consulta em si é de Infrastructure, TASK-010; aqui se testa que `HolidayService` repassa `HolidayQuery` corretamente e não corrompe o resultado).

## Out of Scope

- Implementação real de SQL/EF Core para ordenação/filtro (TASK-010).
- `CreateAsync` (já concluído), `UpdateAsync`, `DeleteAsync` (TASKs seguintes).

## TDD Cycle

### RED

Testes falham porque `GetByIdAsync`/`GetPagedAsync` ainda não existem: (a) `GetByIdAsync` com Id inexistente no fake retorna "não encontrado"; (b) `GetPagedAsync` repassa o `HolidayQuery` recebido exatamente ao repositório e retorna o `PagedResult<Holiday>` produzido pelo fake sem alteração.

### GREEN

Implementar os dois métodos como delegação direta ao repositório, com o tratamento mínimo de "não encontrado" para `GetByIdAsync`.

### REFACTOR

Nenhuma extração adicional necessária além do já feito em TASK-004.

## Test Scenarios

- **TS-001**
  Given: um fake de `IHolidayRepository` sem registro para `Id=99`.
  When: `GetByIdAsync(99, ct)` é chamado.
  Then: o retorno indica "não encontrado" (ex.: `null`).

- **TS-002**
  Given: um fake de `IHolidayRepository` configurado para retornar um `PagedResult<Holiday>` pré-definido quando chamado com um `HolidayQuery` específico.
  When: `GetPagedAsync` é chamado com esse `HolidayQuery`.
  Then: o `HolidayQuery` recebido pelo fake é idêntico ao informado, e o `PagedResult<Holiday>` retornado por `HolidayService` é o mesmo produzido pelo fake (AC-008/AC-009 são responsabilidade da implementação real do repositório, testada em TASK-010; aqui garante-se apenas o repasse correto).

## Implementation Notes

- A ordenação (BR-008) e os filtros (BR-009/BR-010) são executados pela consulta real em Infrastructure (SDD-002/TASK-010) — esta TASK garante apenas que `HolidayService` não introduz nenhuma transformação adicional sobre `HolidayQuery`/`PagedResult`.

## Expected Files

- `src/HolidayHub.Application/Services/HolidayService.cs` (modificado)
- `tests/HolidayHub.Application.Tests/HolidayServiceQueryTests.cs`

## Validation Commands

```
dotnet test tests/HolidayHub.Application.Tests
dotnet build
```

## Acceptance Checklist

- [x] TS-001 implementado e verde
- [x] TS-002 implementado e verde
- [x] build executado com sucesso
- [x] regressão dos testes existentes executada
- [x] nenhum requisito fora do escopo implementado

## Harness Impact

None (a evidência executável de paginação/filtro ocorre em HC-012/013/014, via TASK-019/TASK-033).

## Completion Evidence

- arquivos criados/modificados;
- testes criados: TS-001, TS-002;
- resultado do RED/GREEN;
- resultado da regressão;
- comandos executados;
- commit sugerido.

## Handoff

Conclusão desbloqueia TASK-006 (Application: HolidayService.UpdateAsync).
