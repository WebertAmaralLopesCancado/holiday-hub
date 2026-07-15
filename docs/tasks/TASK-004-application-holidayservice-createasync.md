# TASK-004 — Application: HolidayService.CreateAsync

## Status

VERIFIED

## Objective

Implementar `IHolidayService.CreateAsync`, incluindo validação de campos obrigatórios e rejeição de colisão de chave natural.

## Why

É a primeira operação de CRUD manual (FR-001) e estabelece o padrão de teste (fake de `IHolidayRepository`) reutilizado pelas próximas TASKs de Application.

## Requirements

FR-001

## SDD References

SDD-001
- BR-001
- BR-002
- BR-003
- AC-001
- AC-002

## ADR References

ADR-004 (Holiday Identity and Synchronization Strategy), ADR-006 (Application Flow and API Contract Strategy)

## Dependencies

TASK-003

## Scope

- Criar `IHolidayService` (interface) e `HolidayService` (implementação) em `HolidayHub.Application`.
- Implementar `CreateAsync(string name, DateOnly date, string? description, string? legislation, string? type, CancellationToken ct)`: valida `name`/`date` (BR-001); verifica colisão de chave natural via `IHolidayRepository.GetByNaturalKeyAsync` (BR-002); falha com conflito se já existir (BR-003); caso contrário, persiste via `AddAsync` com `IsManuallyModified = false`.
- Testar usando um fake/mock de `IHolidayRepository` (sem banco de dados real).

## Out of Scope

- `GetByIdAsync`, `GetPagedAsync`, `UpdateAsync`, `DeleteAsync` (TASKs seguintes).
- Qualquer chamada HTTP ou persistência real.
- Contrato HTTP (rotas, DTOs) — isso é SDD-004/TASK-017.

## TDD Cycle

### RED

Escrever testes que falham porque `HolidayService`/`CreateAsync` ainda não existem: (a) criar com `Name` vazio deve falhar; (b) criar com `(Date, Name)` já existente (fake repository pré-populado) deve falhar com conflito e não deve chamar `AddAsync`; (c) criar um `Holiday` novo e válido deve chamar `AddAsync` exatamente uma vez com `IsManuallyModified=false`.

### GREEN

Implementar `CreateAsync` com a lógica mínima descrita no Scope para os testes passarem.

### REFACTOR

Extrair a validação de `Name`/`Date` para reutilização pelas próximas TASKs (`UpdateAsync`, TASK-006), mantendo os testes verdes.

## Test Scenarios

- **TS-001**
  Given: `name=""` e `date=2026-01-01`.
  When: `CreateAsync` é chamado.
  Then: a operação falha com erro de validação e `IHolidayRepository.AddAsync` não é chamado (AC-001).

- **TS-002**
  Given: um fake de `IHolidayRepository` que já retorna um `Holiday` existente para `GetByNaturalKeyAsync(2026-01-01, "Confraternização Universal")`.
  When: `CreateAsync` é chamado novamente com a mesma `Date`/`Name`.
  Then: a operação falha com conflito e `AddAsync` não é chamado (AC-002).

- **TS-003**
  Given: um fake de `IHolidayRepository` sem nenhum registro correspondente.
  When: `CreateAsync` é chamado com `name="Tiradentes"`, `date=2026-04-21`.
  Then: `AddAsync` é chamado uma vez com um `Holiday` cujo `IsManuallyModified` é `false`.

## Implementation Notes

- Criação manual **não é upsert** — colisão de chave natural sempre falha (BR-003), diferente do fluxo de sincronização (TASK-008).
- Não implementar CQRS/MediatR (ADR-006) — método direto em uma classe de serviço.

## Expected Files

- `src/HolidayHub.Application/Services/IHolidayService.cs`
- `src/HolidayHub.Application/Services/HolidayService.cs`
- `tests/HolidayHub.Application.Tests/HolidayServiceCreateTests.cs`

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

HC-003 (contribui — proteção de chave natural, verificação executável ocorre em TASK-033).

## Completion Evidence

- arquivos criados/modificados;
- testes criados: TS-001 a TS-003;
- resultado do RED/GREEN;
- resultado da regressão;
- comandos executados;
- commit sugerido.

## Handoff

Conclusão desbloqueia TASK-005 (Application: HolidayService GetByIdAsync/GetPagedAsync).
