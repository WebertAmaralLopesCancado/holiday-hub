# TASK-002 — Domain: Holiday Entity and Invariants

## Status

VERIFIED

## Objective

Implementar a entidade `Holiday` no projeto `HolidayHub.Domain`, com suas propriedades e os únicos invariantes que pertencem ao domínio.

## Why

`Holiday` é a única entidade do domínio (ADR-002) e a base sobre a qual toda a Application, Infrastructure, Worker e API são construídas. Nenhuma outra TASK de código pode existir sem ela.

## Requirements

FR-001, DATA-001, NFR-002

## SDD References

SDD-001
- BR-001
- Data and Contracts → Entidade `Holiday`

## ADR References

ADR-002 (Domain Model Approach), ADR-004 (Holiday Identity and Synchronization Strategy), ADR-007 (Date Representation)

## Dependencies

TASK-001

## Scope

- Criar a classe `Holiday` em `HolidayHub.Domain` com as propriedades: `Id` (int), `Date` (`DateOnly`), `Name` (string), `Description` (string?), `Legislation` (string?), `Type` (string?), `IsManuallyModified` (bool, default `false`).
- Implementar validação garantindo que `Name` não seja vazio/nulo e que `Date` seja informada (BR-001) na criação/alteração da entidade.
- Não implementar persistência, repositório ou qualquer dependência externa.

## Out of Scope

- `IHolidayRepository` e qualquer outra interface de Application (TASK-003).
- Lógica de chave natural/deduplicação (isso é responsabilidade de Application/Infrastructure ao consultar por `Date`+`Name`; a entidade apenas carrega essas propriedades).
- Qualquer atributo do payload externo além dos já definidos (`startTime`, `endTime`, `variableDates` não são persistidos — ver SDD-001).

## TDD Cycle

### RED

Escrever testes que falham porque a classe `Holiday` ainda não existe ou não valida `Name`/`Date`: (a) construir/atualizar um `Holiday` com `Name` vazio deve ser rejeitado; (b) construir/atualizar um `Holiday` sem `Date` deve ser rejeitado; (c) construir um `Holiday` válido deve expor as propriedades corretamente, incluindo `IsManuallyModified = false` por padrão.

### GREEN

Implementar a classe `Holiday` com o mínimo necessário para os testes acima passarem: validação de `Name`/`Date` no construtor (ou método de fábrica) e nas operações de alteração, e as propriedades descritas em Data and Contracts.

### REFACTOR

Extrair validação repetida entre construção e atualização, se necessário, sem alterar o comportamento observável dos testes.

## Test Scenarios

- **TS-001**
  Given: uma tentativa de criar um `Holiday` com `Name` vazio.
  When: a entidade é construída/validada.
  Then: a operação falha com um erro de validação (BR-001).

- **TS-002**
  Given: uma tentativa de criar um `Holiday` sem `Date`.
  When: a entidade é construída/validada.
  Then: a operação falha com um erro de validação (BR-001).

- **TS-003**
  Given: `Name="Confraternização Universal"` e `Date=2026-01-01`.
  When: um `Holiday` é criado com esses valores.
  Then: a entidade é criada com sucesso, `IsManuallyModified` é `false`, e as demais propriedades opcionais são nulas/vazias por padrão.

## Implementation Notes

- `Date` é `DateOnly` (ADR-007) — não usar `DateTime`/`DateTimeOffset`.
- `IsManuallyModified` inicia sempre `false`; sua transição para `true` é responsabilidade da Application (TASK-006), não desta TASK.
- Não adicionar Value Objects para `Name`/`Date` — rejeitado explicitamente por ADR-002.

## Expected Files

- `src/HolidayHub.Domain/Holiday.cs`
- `tests/HolidayHub.Domain.Tests/HolidayTests.cs`

## Validation Commands

```
dotnet test tests/HolidayHub.Domain.Tests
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

None.

## Completion Evidence

- arquivos criados: `Holiday.cs`, `HolidayTests.cs`;
- arquivos modificados: nenhum;
- testes criados: TS-001 a TS-003;
- resultado do RED (testes falhando antes da implementação);
- resultado do GREEN (testes passando após a implementação);
- resultado da regressão (`dotnet test` completo da solução);
- comandos executados;
- commit sugerido.

## Handoff

Conclusão desbloqueia TASK-003 (Application: ports and query/result DTOs).
