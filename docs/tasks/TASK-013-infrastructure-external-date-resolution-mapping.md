# TASK-013 — Infrastructure: External Holiday Date Resolution Mapping

## Status

VERIFIED

## Objective

Implementar a resolução de `syncYear` + `ExternalHolidayDto` para feriados com `Date` completa, cobrindo feriado fixo, feriado móvel resolvido, e os casos de não resolução (ano ausente, `variableDates` vazio, formato inválido), completando `IExternalHolidayApiClient.GetResolvedHolidaysAsync`.

## Why

Fecha a lacuna identificada na Architecture Review de ADR-004/ADR-005: a fonte externa não fornece ano diretamente, e esta é a implementação formal da estratégia já decidida.

## Requirements

FR-005, INT-001, INT-002, DATA-002

## SDD References

SDD-003
- BR-003
- BR-004
- BR-005
- BR-006
- BR-007
- BR-008
- AC-003
- AC-004
- AC-005
- AC-010

## ADR References

ADR-004 (Holiday Identity and Synchronization Strategy — Architecture Review), ADR-005 (Worker Execution and External API Integration — Architecture Review), ADR-007 (Date Representation — Architecture Review)

## Dependencies

TASK-012

## Scope

- Implementar `IExternalHolidayApiClient.GetResolvedHolidaysAsync(int syncYear, CancellationToken ct)` (interface definida em TASK-003) usando o cliente de busca/desserialização de TASK-012.
- Para cada `ExternalHolidayDto`: se `Date` não vazio e válido (`DD/MM`), resolver `DateOnly(syncYear, MM, DD)` (BR-003); se `Date` vazio, buscar `VariableDates[syncYear.ToString()]` e, se válido, resolver `DateOnly(syncYear, MM, DD)` (BR-004); caso contrário (formato inválido, `variableDates` vazio, ou ano ausente), excluir o item do resultado e registrar um aviso identificando `Title` e o motivo (BR-005).
- Mapear `Name`←`Title`, `Description`←`Description`, `Legislation`←`Legislation`, `Type`←`Type` (BR-006/BR-007); não incluir `StartTime`/`EndTime`/`VariableDates` no resultado (BR-008).

## Out of Scope

- Chamada HTTP/desserialização bruta (já concluída em TASK-012).
- Timeout/retry (TASK-014).
- Orquestração do Worker/determinação do `syncYear` a partir do relógio (TASK-015).

## TDD Cycle

### RED

Testes falham porque a resolução ainda não existe: (a) um registro com `date="25/12"` e `syncYear=2026` deve resolver `DateOnly(2026,12,25)`; (b) um registro com `date=""` e `variableDates={"2026":"03/04"}` deve resolver `DateOnly(2026,4,3)` para `syncYear=2026`; (c) um registro com `date=""` e `variableDates` sem a chave `"2026"` deve ser excluído do resultado, com um aviso logado; (d) um registro com `date="31/02"` (inválido) deve ser excluído do resultado, com um aviso logado; (e) um registro com `date=""` e `variableDates={}` deve ser excluído do resultado.

### GREEN

Implementar a lógica de resolução mínima descrita no Scope para os testes passarem, usando um logger injetado (capturável em teste).

### REFACTOR

Extrair a validação de `DD/MM` para um método privado reutilizado pelos dois caminhos (fixo e móvel), mantendo os testes verdes.

## Test Scenarios

- **TS-001**
  Given: `ExternalHolidayDto { Date = "25/12", Title = "Natal", VariableDates = {} }` e `syncYear=2026`.
  When: `GetResolvedHolidaysAsync(2026, ct)` é chamado.
  Then: o resultado contém um item com `Date = DateOnly(2026,12,25)`, `Name = "Natal"` (AC-003).

- **TS-002**
  Given: `ExternalHolidayDto { Date = "", Title = "Sexta-Feira da Paixão", VariableDates = {"2026":"03/04"} }` e `syncYear=2026`.
  When: `GetResolvedHolidaysAsync(2026, ct)` é chamado.
  Then: o resultado contém um item com `Date = DateOnly(2026,4,3)` (AC-004).

- **TS-003**
  Given: o mesmo DTO de TS-002, mas `VariableDates = {"2020":"10/04"}` (sem a chave `"2026"`).
  When: `GetResolvedHolidaysAsync(2026, ct)` é chamado.
  Then: o resultado não contém item para esse feriado, e um log de aviso identifica `Title` e o ano ausente (AC-005).

- **TS-004**
  Given: `ExternalHolidayDto { Date = "31/02", Title = "Data Inválida", VariableDates = {} }`.
  When: `GetResolvedHolidaysAsync` é chamado com qualquer `syncYear`.
  Then: o resultado não contém item para esse feriado, e um log de aviso identifica `Title` e o motivo "formato de data inválido" (AC-010).

- **TS-005**
  Given: `ExternalHolidayDto { Date = "", Title = "Sem Datas", VariableDates = {} }`.
  When: `GetResolvedHolidaysAsync` é chamado com qualquer `syncYear`.
  Then: o resultado não contém item para esse feriado.

## Implementation Notes

- `syncYear` é sempre recebido como parâmetro explícito, nunca inferido internamente (ADR-004/ADR-005, Architecture Review).
- Distinção formal: esta TASK trata apenas de falha de **resolução de registro individual** — falha de **payload inteiro** (JSON não desserializável) é tratada em TASK-014.

## Expected Files

- `src/HolidayHub.Infrastructure/ExternalApi/ExternalHolidayApiClient.cs` (modificado)
- `src/HolidayHub.Infrastructure/ExternalApi/HolidayDateResolver.cs`
- `tests/HolidayHub.Infrastructure.Tests/HolidayDateResolverTests.cs`

## Validation Commands

```
dotnet test tests/HolidayHub.Infrastructure.Tests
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

HC-004 (contribui), HC-006 (contribui) — execução em TASK-033.

## Completion Evidence

- arquivos criados/modificados;
- testes criados: TS-001 a TS-005;
- resultado do RED/GREEN;
- resultado da regressão;
- comandos executados;
- commit sugerido.

## Handoff

Conclusão desbloqueia TASK-014 (Infrastructure: external API HTTP resilience).
