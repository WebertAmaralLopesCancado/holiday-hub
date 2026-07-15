# TASK-009 — Infrastructure: DbContext, EF Mapping and Initial Migration

## Status

VERIFIED

## Objective

Criar `HolidayHubDbContext`, o mapeamento EF Core da entidade `Holiday` e a migration inicial que cria a tabela `Holidays` com o índice único `(Date, Name)`.

## Why

É o primeiro artefato de persistência real; toda TASK de Infrastructure/Worker/API subsequente depende de um schema criado e testável.

## Requirements

DATA-001, NFR-004, DEL-002

## SDD References

SDD-002
- BR-001
- BR-002
- BR-003
- AC-001
- AC-002
- AC-003

## ADR References

ADR-003 (Persistence Strategy), ADR-007 (Date Representation)

## Dependencies

TASK-003

## Scope

- Criar `HolidayHubDbContext` (EF Core) em `HolidayHub.Infrastructure`, referenciando `Holiday` (Domain).
- Configurar o mapeamento Fluent API: `Id` (PK, identity), `Date` (`DateOnly`, mapeamento nativo do EF Core 8), `Name`, `Description`, `Legislation`, `Type`, `IsManuallyModified` — conforme SDD-002 Data and Contracts.
- Criar o índice único `UX_Holidays_Date_Name` sobre `(Date, Name)`.
- Criar a migration inicial (`dotnet ef migrations add InitialCreate`).
- Testar contra SQLite real (nunca o provider EF Core InMemory — ADR-003/ADR-009): aplicar a migration e verificar a existência da tabela/índice; verificar que uma segunda inserção com a mesma `(Date, Name)` é rejeitada pelo banco; verificar round-trip de `DateOnly` sem deslocamento.

## Out of Scope

- `HolidayRepository` (métodos de CRUD/consulta) — TASK-010.
- Comportamento transacional de lote de sincronização — TASK-011.
- Aplicação automática de migrations no startup dos hosts (Api/Worker) — TASK-015/TASK-016.

## TDD Cycle

### RED

Testes de integração falham porque `HolidayHubDbContext`/migration ainda não existem: (a) aplicar migrations em um banco SQLite novo e verificar que a tabela `Holidays` existe com as colunas esperadas; (b) inserir dois registros com a mesma `(Date, Name)` diretamente via `DbContext` e esperar uma violação de constraint na segunda inserção; (c) inserir um registro com `Date=2026-12-25` e lê-lo de volta, esperando `DateOnly(2026,12,25)` exato.

### GREEN

Implementar `HolidayHubDbContext`, o mapeamento e a migration inicial até os testes acima passarem, usando uma instância de SQLite real isolada para o teste (ex.: `Data Source=:memory:` com conexão mantida aberta, ou arquivo temporário único).

### REFACTOR

Organizar a configuração de mapeamento em uma classe `IEntityTypeConfiguration<Holiday>` dedicada, mantendo os testes verdes.

## Test Scenarios

- **TS-001**
  Given: um banco SQLite novo e vazio.
  When: as migrations são aplicadas (`Database.MigrateAsync()`).
  Then: a tabela `Holidays` existe com as colunas `Id, Date, Name, Description, Legislation, Type, IsManuallyModified` (AC-001).

- **TS-002**
  Given: um `Holiday` já persistido com `Date=2026-01-01, Name="Confraternização Universal"`.
  When: uma segunda inserção com a mesma `Date`/`Name` é tentada diretamente via `DbContext.SaveChangesAsync`.
  Then: a operação lança uma exceção de violação de constraint única (AC-002).

- **TS-003**
  Given: um `Holiday` persistido com `Date=2026-12-25`.
  When: o registro é lido de volta via `DbContext`.
  Then: o valor de `Date` é exatamente `DateOnly(2026, 12, 25)` (AC-003).

## Implementation Notes

- SQLite real em testes, nunca o provider EF Core InMemory (ADR-003, ADR-009).
- `Date` mapeada como `DateOnly` nativo do EF Core 8, sem conversor customizado (ADR-007).
- Migration é o mecanismo de DEL-002 (script de criação do banco) — não criar um script SQL manual paralelo.

## Expected Files

- `src/HolidayHub.Infrastructure/Persistence/HolidayHubDbContext.cs`
- `src/HolidayHub.Infrastructure/Persistence/Configurations/HolidayConfiguration.cs`
- `src/HolidayHub.Infrastructure/Persistence/Migrations/*InitialCreate*`
- `tests/HolidayHub.Infrastructure.Tests/HolidayHubDbContextTests.cs`

## Validation Commands

```
dotnet ef migrations add InitialCreate --project src/HolidayHub.Infrastructure
dotnet test tests/HolidayHub.Infrastructure.Tests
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

HC-003 (contribui — execução em TASK-033).

## Completion Evidence

- arquivos criados/modificados;
- testes criados: TS-001 a TS-003;
- resultado do RED/GREEN;
- resultado da regressão;
- comandos executados;
- commit sugerido.

## Handoff

Conclusão desbloqueia TASK-010 (Infrastructure: HolidayRepository implementation).
