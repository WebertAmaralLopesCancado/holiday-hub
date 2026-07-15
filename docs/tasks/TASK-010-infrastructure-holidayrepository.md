# TASK-010 — Infrastructure: HolidayRepository Implementation

## Status

VERIFIED

## Objective

Implementar `HolidayRepository : IHolidayRepository` sobre `HolidayHubDbContext`, incluindo consulta paginada/filtrada real.

## Why

É a implementação concreta que permite a Application (já testada com fakes) operar sobre dados reais, habilitando FR-002/003/004 de ponta a ponta a partir da API (TASK-017 em diante).

## Requirements

DATA-001, DATA-002, NFR-004

## SDD References

SDD-001
- BR-008
- BR-009
- BR-010

SDD-002
- BR-005
- AC-005

## ADR References

ADR-003 (Persistence Strategy)

## Dependencies

TASK-009

## Scope

- Implementar `HolidayRepository` com: `GetByIdAsync`, `GetByNaturalKeyAsync`, `GetPagedAsync` (traduzindo `HolidayQuery` em `Where`/`OrderBy`/`Skip`/`Take` executados no banco), `AddAsync`, `UpdateAsync`, `DeleteAsync` (exclusão física — BR-005 de SDD-002).
- Testar contra SQLite real: ordenação por `Date` ascendente/`Name` ascendente em empate (BR-008); filtro de nome case-insensitive/contains (BR-009); filtro de data exata (BR-010); persistência sobrevivendo à reabertura do `DbContext` (simulando reinício do processo, AC-005 de SDD-002).

## Out of Scope

- Transação de lote de sincronização (TASK-011).
- Qualquer chamada HTTP externa (TASK-012 em diante).
- Endpoints HTTP (TASK-017 em diante).

## TDD Cycle

### RED

Testes de integração falham porque `HolidayRepository` ainda não existe: (a) `GetPagedAsync` sem filtros retorna os registros ordenados por `Date` ascendente; (b) `GetPagedAsync` com `NameFilter="natal"` (minúsculo) retorna um registro cujo `Name="Natal"`; (c) `GetPagedAsync` com `DateFilter` retorna apenas o registro com aquela data exata; (d) dados inseridos e o `DbContext` reaberto (nova instância, mesma string de conexão de arquivo) ainda retornam os dados.

### GREEN

Implementar os métodos do repositório com consultas LINQ-to-Entities mínimas para os testes passarem.

### REFACTOR

Extrair a composição do filtro/ordenação de `GetPagedAsync` para um método privado legível, mantendo os testes verdes.

## Test Scenarios

- **TS-001**
  Given: três `Holiday` persistidos com datas diferentes.
  When: `GetPagedAsync` é chamado sem filtros.
  Then: os itens retornados estão ordenados por `Date` ascendente (BR-008).

- **TS-002**
  Given: um `Holiday` persistido com `Name="Natal"`.
  When: `GetPagedAsync` é chamado com `NameFilter="natal"`.
  Then: o registro é retornado (BR-009).

- **TS-003**
  Given: um `Holiday` persistido com `Date=2026-12-25` entre outros com datas diferentes.
  When: `GetPagedAsync` é chamado com `DateFilter=2026-12-25`.
  Then: apenas esse registro é retornado (BR-010).

- **TS-004**
  Given: dados persistidos em um arquivo SQLite via uma instância de `HolidayHubDbContext`.
  When: uma nova instância do `DbContext` é criada apontando para o mesmo arquivo (simulando reinício de processo).
  Then: os dados persistidos continuam disponíveis via `GetPagedAsync` (SDD-002 AC-005).

## Implementation Notes

- SQLite real em todos os testes (nunca EF Core InMemory).
- `GetPagedAsync` deve empurrar `Where`/`OrderBy`/`Skip`/`Take` para o banco (não filtrar/paginar em memória).

## Expected Files

- `src/HolidayHub.Infrastructure/Persistence/HolidayRepository.cs`
- `tests/HolidayHub.Infrastructure.Tests/HolidayRepositoryTests.cs`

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
- [x] build executado com sucesso
- [x] regressão dos testes existentes executada
- [x] nenhum requisito fora do escopo implementado

## Harness Impact

HC-002 (contribui), HC-012 (contribui), HC-013 (contribui), HC-014 (contribui) — execução em TASK-033.

## Completion Evidence

- arquivos criados/modificados;
- testes criados: TS-001 a TS-004;
- resultado do RED/GREEN;
- resultado da regressão;
- comandos executados;
- commit sugerido.

## Handoff

Conclusão desbloqueia TASK-011 (Infrastructure: transactional synchronization batch).
