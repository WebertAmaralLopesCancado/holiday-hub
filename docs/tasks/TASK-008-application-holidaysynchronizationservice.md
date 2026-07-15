# TASK-008 — Application: HolidaySynchronizationService.SynchronizeAsync

## Status

VERIFIED

## Objective

Implementar `IHolidaySynchronizationService.SynchronizeAsync(syncYear, ct)`, garantindo upsert idempotente por chave natural com proteção de registros editados manualmente.

## Why

Habilita FR-005/DATA-002 (sincronização automática) de forma consistente com a edição manual (FR-003), e conclui o conjunto de serviços de Application, permitindo que Worker (TASK-015) e Infrastructure (TASK-009 em diante) sejam construídos sobre uma base de regras já testada e estável.

## Requirements

FR-005, DATA-002, NFR-007

## SDD References

SDD-001
- BR-005
- BR-006
- BR-011
- AC-004
- AC-005
- AC-006
- AC-010
- AC-011
- AC-012

## ADR References

ADR-004 (Holiday Identity and Synchronization Strategy — Architecture Review), ADR-005 (Worker Execution and External API Integration — Architecture Review)

## Dependencies

TASK-007

## Scope

- Criar `IHolidaySynchronizationService`/`HolidaySynchronizationService` em `HolidayHub.Application`.
- Implementar `SynchronizeAsync(int syncYear, CancellationToken ct)`: obtém a lista de feriados já resolvidos para `syncYear` via `IExternalHolidayApiClient` (fake nos testes desta TASK); para cada item, busca por chave natural via `IHolidayRepository.GetByNaturalKeyAsync`; se não existir, insere (`IsManuallyModified=false`); se existir e `IsManuallyModified=false`, atualiza os campos descritivos (`Description`, `Legislation`, `Type`); se existir e `IsManuallyModified=true`, não altera nada; retorna um `SynchronizationResult` com contagens (inseridos, atualizados, protegidos, não resolvidos — este último sempre `0` nesta TASK, pois a resolução/skip de registros inválidos é responsabilidade de Infrastructure, TASK-013; aqui a lista de entrada já vem resolvida pelo fake de `IExternalHolidayApiClient`).
- `syncYear` é recebido como parâmetro explícito — nunca lido de `DateTime.Now`/relógio do sistema dentro deste serviço.

## Out of Scope

- Determinação do `syncYear` a partir do relógio do sistema (isso é responsabilidade do Worker, TASK-015).
- Resolução de `DD/MM`/`variableDates` (isso é responsabilidade de Infrastructure, TASK-013) — nesta TASK, o fake de `IExternalHolidayApiClient` já retorna feriados com `Date` resolvida.
- Persistência transacional real (TASK-011).

## TDD Cycle

### RED

Testes falham porque `HolidaySynchronizationService` ainda não existe: (a) um feriado retornado pelo fake externo cuja chave natural não existe no fake de repositório deve ser inserido com `IsManuallyModified=false`; (b) um feriado cuja chave natural já existe com `IsManuallyModified=false` deve ser atualizado; (c) um feriado cuja chave natural já existe com `IsManuallyModified=true` não deve sofrer nenhuma chamada de escrita; (d) chamar `SynchronizeAsync` duas vezes seguidas com o mesmo `syncYear` e o mesmo conjunto de dados externos não deve alterar a contagem total de registros do fake (idempotência); (e) chamar `SynchronizeAsync` com um `syncYear` diferente para o mesmo `Name` deve inserir um novo registro (transição de ano), sem afetar o registro do ano anterior.

### GREEN

Implementar `SynchronizeAsync` com a lógica mínima de upsert com proteção descrita no Scope.

### REFACTOR

Extrair a decisão "inserir vs. atualizar vs. proteger" em um método privado testável indiretamente, mantendo os testes verdes.

## Test Scenarios

- **TS-001**
  Given: um fake de `IExternalHolidayApiClient` retornando um feriado `Name="Tiradentes", Date=2026-04-21` para `syncYear=2026`, e um fake de `IHolidayRepository` sem registro correspondente.
  When: `SynchronizeAsync(2026, ct)` é chamado.
  Then: `IHolidayRepository.AddAsync` é chamado uma vez com `IsManuallyModified=false` (AC-006).

- **TS-002**
  Given: um `Holiday` existente no fake com a mesma chave natural do item retornado pelo fake externo, `IsManuallyModified=false`, e `Description` diferente da retornada pela fonte.
  When: `SynchronizeAsync(2026, ct)` é chamado.
  Then: `IHolidayRepository.UpdateAsync` é chamado refletindo a nova `Description` (AC-005).

- **TS-003**
  Given: o mesmo cenário de TS-002, mas com `IsManuallyModified=true`.
  When: `SynchronizeAsync(2026, ct)` é chamado.
  Then: nenhuma chamada de escrita (`AddAsync`/`UpdateAsync`) ocorre para esse registro (AC-004).

- **TS-004**
  Given: o cenário de TS-001 já processado uma vez.
  When: `SynchronizeAsync(2026, ct)` é chamado uma segunda vez com o mesmo fake externo.
  Then: nenhuma nova inserção ocorre para a mesma chave natural (idempotência, AC-012).

- **TS-005**
  Given: um `Holiday` existente com `Date=2026-12-25, Name="Natal"`, e um fake externo que, para `syncYear=2027`, retorna `Name="Natal", Date=2027-12-25`.
  When: `SynchronizeAsync(2027, ct)` é chamado.
  Then: um novo registro é inserido para `2027-12-25`/"Natal", e o registro de 2026 permanece inalterado no fake (AC-011).

## Implementation Notes

- `syncYear` é sempre um parâmetro explícito (ADR-004/ADR-005, Architecture Review) — os testes desta TASK usam valores literais (`2026`, `2027`), sem qualquer abstração de relógio.
- A contagem de "não resolvidos" no `SynchronizationResult` permanece `0` nesta TASK; passará a refletir a realidade apenas quando integrada ao `IExternalHolidayApiClient` real (TASK-013/015).

## Expected Files

- `src/HolidayHub.Application/Services/IHolidaySynchronizationService.cs`
- `src/HolidayHub.Application/Services/HolidaySynchronizationService.cs`
- `src/HolidayHub.Application/Services/SynchronizationResult.cs`
- `tests/HolidayHub.Application.Tests/HolidaySynchronizationServiceTests.cs`

## Validation Commands

```
dotnet test tests/HolidayHub.Application.Tests
dotnet build
```

## Acceptance Checklist

- [x] TS-001 implementado e verde
- [x] TS-002 implementado e verde
- [x] TS-003 implementado e verde
- [x] TS-004 implementado e verde
- [x] TS-005 implementado e verde
- [x] build executado com sucesso
- [x] regressão dos testes existentes executada
- [x] nenhum requisito fora do escopo implementado

## Harness Impact

HC-001 (contribui), HC-004 (contribui), HC-005 (contribui) — execução em TASK-033.

## Completion Evidence

- arquivos criados/modificados;
- testes criados: TS-001 a TS-005;
- resultado do RED/GREEN;
- resultado da regressão;
- comandos executados;
- commit sugerido.

## Handoff

Conclusão desbloqueia TASK-009 (Infrastructure: DbContext, EF mapping and initial migration).
