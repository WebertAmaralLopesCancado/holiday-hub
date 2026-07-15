# SDD-002 — Persistence and Infrastructure

## Status

Approved for Task Decomposition

## Purpose

Especificar o schema da tabela `Holidays`, a estratégia de migrations, o mapeamento de `DateOnly`, o comportamento transacional da sincronização e a implementação de `IHolidayRepository` sobre EF Core + SQLite.

## Requirements

DATA-001, DATA-002, DEL-002, NFR-004

## Architecture Decisions

ADR-003 (Persistence Strategy), ADR-004 (Holiday Identity and Synchronization Strategy), ADR-007 (Date Representation)

## Scope

- Schema conceitual da tabela `Holidays` (colunas, tipos, nulabilidade, chaves).
- Estratégia de migrations (EF Core Migrations) e responsabilidade por aplicá-las.
- Mapeamento de `DateOnly` no EF Core 8 / SQLite.
- Implementação de `HolidayRepository : IHolidayRepository` (porta definida em SDD-001).
- Comportamento transacional de um ciclo de sincronização.

## Out of Scope

- Regras de negócio de domínio (definidas em SDD-001; esta especificação apenas garante que elas sejam persistíveis e que a constraint de unicidade exista fisicamente no banco).
- Mapeamento do JSON externo e resolução de data (SDD-003).
- Contratos HTTP (SDD-004).

## Design

### Schema da tabela `Holidays`

Uma única tabela, correspondente 1:1 à entidade `Holiday` (SDD-001). O índice único sobre `(Date, Name)` é a materialização física da chave natural definida em ADR-004/BR-002 de SDD-001 — garantindo a regra mesmo que uma futura alteração de código pule a verificação em Application.

### Migrations

EF Core Migrations é o mecanismo de criação/evolução do schema (ADR-003), satisfazendo DEL-002. Tanto `HolidayHub.Api` quanto `HolidayHub.Worker` aplicam migrations pendentes automaticamente na inicialização (`Database.MigrateAsync()`), de forma idempotente — qualquer um dos dois processos, iniciado primeiro, cria o schema; o avaliador não precisa executar um passo manual de setup de banco.

### Mapeamento de `DateOnly`

A coluna `Date` usa o suporte nativo do EF Core 8 para `DateOnly`, mapeado para uma coluna com afinidade `DATE`/`TEXT` no SQLite, armazenada em formato `yyyy-MM-dd` — sem conversor customizado (ADR-007).

### Comportamento transacional da sincronização

Um ciclo de sincronização (disparado pelo Worker — SDD-003) processa o lote de feriados resolvidos (com data completa, ver SDD-001 BR-006) dentro de **uma única transação de banco de dados**: todas as inserções/atualizações do ciclo são confirmadas (`commit`) juntas ao final, ou nenhuma delas é aplicada em caso de falha (`rollback`) — nenhuma escrita parcial de um ciclo é persistida. Isso é distinto de "feriados não resolvidos" (SDD-001 BR-006), que simplesmente não entram no lote a ser persistido — não é uma falha de transação, é uma exclusão esperada do lote.

### Implementação de `IHolidayRepository`

`HolidayRepository` implementa a interface definida em SDD-001 usando `HolidayHubDbContext` diretamente (sem Generic Repository, ADR-003). `GetPagedAsync` traduz `HolidayQuery` (SDD-001) em uma consulta EF Core com `Where`/`OrderBy`/`Skip`/`Take` executada no banco (não em memória), garantindo que a paginação e os filtros escalem com o crescimento da tabela.

## Components

- `HolidayHubDbContext` (EF Core `DbContext`).
- Configuração de mapeamento da entidade `Holiday` (Fluent API).
- `HolidayRepository` (implementação de `IHolidayRepository`).
- Migrations (histórico de schema gerado pelo EF Core).
- Configuração de connection string (appsettings/variável de ambiente).

## Data and Contracts

### Tabela `Holidays`

| Column | Type (SQLite) | Nullable | Constraint |
|--------|----------------|----------|------------|
| `Id` | `INTEGER` | No | Primary Key, Autoincrement |
| `Date` | `TEXT` (afinidade DATE, `yyyy-MM-dd`) | No | Parte do índice único `UX_Holidays_Date_Name` |
| `Name` | `TEXT` | No | Parte do índice único `UX_Holidays_Date_Name` |
| `Description` | `TEXT` | Yes | — |
| `Legislation` | `TEXT` | Yes | — |
| `Type` | `TEXT` | Yes | — |
| `IsManuallyModified` | `INTEGER` (booleano 0/1) | No | Default `0` |

Índice: `UX_Holidays_Date_Name` — **único**, sobre `(Date, Name)` (materializa BR-002 de SDD-001).

### Configuração

| Setting | Purpose |
|---------|---------|
| `ConnectionStrings:HolidayHubDatabase` | Connection string do SQLite (ex.: caminho do arquivo). Lida de `appsettings.json`, sobrescrevível por variável de ambiente. Usada igualmente por `HolidayHub.Api` e `HolidayHub.Worker` (mesmo banco de dados). |

## Business Rules

- **BR-001**: O índice único `(Date, Name)` é aplicado no nível do banco de dados, não apenas validado em código de aplicação — uma tentativa de inserção duplicada é rejeitada pelo próprio SQLite mesmo que a verificação em Application seja contornada.
- **BR-002**: Migrations pendentes são aplicadas automaticamente na inicialização de qualquer um dos dois processos (`Api` ou `Worker`) que iniciar primeiro; nenhum passo manual de setup de banco é exigido do avaliador.
- **BR-003**: A coluna `Date` armazena e recupera valores `DateOnly` sem qualquer conversão de fuso horário ou deslocamento de dia (ADR-007).
- **BR-004**: Todas as escritas (inserções/atualizações) de um único ciclo de sincronização são executadas dentro de uma única transação de banco de dados — falha parcial resulta em rollback completo do ciclo.
- **BR-005**: Exclusão é sempre física (`DELETE`), nunca lógica (soft-delete), consistente com SDD-001 BR-007.

## Error Scenarios

| Scenario | Expected Behavior |
|----------|--------------------|
| Inserção com `(Date, Name)` já existente, contornando validação de Application | Banco de dados rejeita com violação de constraint única; repositório propaga o erro para a camada chamadora tratar. |
| Falha de I/O do SQLite durante um ciclo de sincronização (ex.: disco cheio) | Transação inteira do ciclo é revertida (rollback); nenhuma escrita parcial persiste; erro é logado pelo Worker (SDD-003). |
| Processo reinicia após dados terem sido sincronizados | Dados persistidos permanecem disponíveis (arquivo SQLite não é volátil) — nenhuma perda de dados por reinício de processo. |

## Acceptance Criteria

- **AC-001**: Dado que o banco de dados ainda não existe, quando `HolidayHub.Api` ou `HolidayHub.Worker` inicia, então a tabela `Holidays` é criada automaticamente com o schema definido, sem intervenção manual.
- **AC-002**: Dado um `Holiday` já persistido com `Date=2026-01-01, Name="Confraternização Universal"`, quando uma segunda inserção com a mesma `Date` e `Name` é tentada diretamente no repositório, então o banco de dados rejeita a operação por violação de índice único.
- **AC-003**: Dado um `Holiday` persistido com `Date=2026-12-25`, quando o registro é lido de volta via `IHolidayRepository`, então o valor de `Date` retornado é exatamente `DateOnly(2026, 12, 25)`, sem deslocamento de dia.
- **AC-004**: Dado um ciclo de sincronização que falha após persistir parte de um lote (simulado em teste de integração), quando a falha ocorre, então nenhuma das escritas daquele ciclo permanece no banco de dados (rollback completo).
- **AC-005**: Dado que o processo da API foi reiniciado após uma sincronização anterior, quando uma consulta paginada é executada, então os feriados previamente sincronizados continuam presentes na resposta.

## TDD Expectations

Testes de integração (não unitários) deverão ser escritos antes da implementação para:

- Aplicação automática de migrations na inicialização (AC-001).
- Rejeição de duplicata de chave natural pelo banco de dados real (AC-002), usando SQLite real (nunca o provider EF Core InMemory — ADR-003/ADR-009).
- Fidelidade de ida e volta (round-trip) do valor `DateOnly` (AC-003).
- Comportamento transacional de rollback em falha simulada (AC-004).
- Persistência de dados entre reinicializações do `DbContext`/processo, usando um arquivo SQLite real (não `:memory:` volátil) para este teste específico (AC-005).

## Harness Evidence

- **HC-002**: Provar que os dados persistem entre reinícios do processo da API (encerrar e reiniciar o processo, consultar os dados novamente).
- **HC-003**: Provar que a constraint de unicidade da chave natural `(Date, Name)` é aplicada mesmo após múltiplas execuções do ciclo de sincronização do Worker (nenhuma duplicata surge).

## Dependencies

- Depende de: SDD-001 (define `IHolidayRepository`, `Holiday`, `HolidayQuery`, `PagedResult<Holiday>`).
- É dependência de: SDD-003 (Worker persiste através deste repositório), SDD-004 (API consulta através deste repositório, indiretamente via `IHolidayService`).
