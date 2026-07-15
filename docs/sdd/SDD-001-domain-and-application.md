# SDD-001 — Domain and Application

## Status

Approved for Task Decomposition

## Purpose

Especificar a entidade `Holiday`, as regras de negócio que lhe pertencem, a porta de persistência (`IHolidayRepository`), a porta de integração externa (`IExternalHolidayApiClient`) e os serviços de aplicação que a API e o Worker utilizam para executar CRUD e sincronização — sem duplicar lógica entre os dois processos de entrada.

## Requirements

FR-001, FR-002, FR-003, FR-004, FR-005, DATA-001, DATA-002, NFR-007, NFR-002

## Architecture Decisions

ADR-001 (Solution Architecture and Project Boundaries), ADR-002 (Domain Model Approach), ADR-004 (Holiday Identity and Synchronization Strategy), ADR-006 (Application Flow and API Contract Strategy), ADR-007 (Date Representation)

## Scope

- Entidade de domínio `Holiday` e seus invariantes.
- Interface `IHolidayRepository` (porta de persistência, implementada em Infrastructure — ver SDD-002).
- Interface `IExternalHolidayApiClient` (porta de integração externa, implementada em Infrastructure — ver SDD-003).
- Serviços de aplicação para CRUD (`IHolidayService`) e para sincronização (`IHolidaySynchronizationService`).
- Regras de conflito entre edição manual e sincronização automática.
- Regras de paginação/filtro no nível de Application (contrato de consulta, não a implementação SQL).

## Out of Scope

- Implementação do `DbContext`, mapeamentos EF Core e migrations (SDD-002).
- Implementação do cliente HTTP externo, do ciclo do Worker e do mapeamento do JSON externo (SDD-003).
- Contratos HTTP (rotas, DTOs de request/response, status codes) (SDD-004).
- Interface Angular (SDD-005).

## Architecture Review Resolution

A ambiguidade original registrada nesta seção (resolução de ano ausente no payload externo) foi formalmente revisada e resolvida em **ADR-004 (Architecture Review)**, **ADR-005 (Architecture Review)** e **ADR-007 (Architecture Review)**. A chave natural Data+Nome (ADR-004) e a representação `DateOnly` (ADR-007) foram confirmadas sem alteração; a mecânica de resolução de ano passou a ser formalmente parte de ADR-005, via um parâmetro explícito `syncYear` recebido por `IHolidaySynchronizationService.SynchronizeAsync`. Esta especificação (Business Rules, Acceptance Criteria, Data and Contracts abaixo) foi atualizada de acordo — **nenhuma revisão arquitetural adicional é necessária para este ponto**.

## Design

Esta especificação materializa, ao nível de código, a separação Domain/Application definida em ADR-001 — a existência de portas (`IHolidayRepository`, `IExternalHolidayApiClient`) e de dois serviços de aplicação claramente escopados (CRUD manual vs. sincronização) é a evidência concreta de organização da solução exigida por NFR-002.

### Entidade `Holiday`

`Holiday` é a única entidade do domínio (ADR-002). Representa uma ocorrência resolvida (com ano definido) de um feriado nacional.

- Identidade técnica: `Id` (int, gerado pelo banco de dados — ADR-004).
- Identidade natural (chave de deduplicação): combinação de `Date` + `Name` (ADR-004).
- `IsManuallyModified` indica se o registro já foi alterado manualmente via API (ADR-004) e, portanto, está protegido contra sobrescrita pela sincronização.
- Os únicos invariantes de domínio (ADR-002) são: `Name` não vazio e `Date` obrigatório (BR-001). Os demais atributos (`Description`, `Legislation`, `Type`) são descritivos, sem regra de negócio associada além de refletirem fielmente o valor retornado pela fonte externa.
- A entidade não persiste `startTime`, `endTime` nem o mapa bruto `variableDates` do payload externo — ver "Data and Contracts" para a justificativa dessa exclusão.

### Serviços de Aplicação

Dois serviços de aplicação distintos, cada um consumido por um processo de entrada diferente — **não é uma separação CQRS** (não há modelos de leitura/escrita distintos; ambos operam sobre a mesma entidade `Holiday` através do mesmo `IHolidayRepository`). A separação existe apenas porque API e Worker acionam casos de uso diferentes.

- **`IHolidayService`** (usado pela API — SDD-004): expõe as operações de CRUD manual — criar, obter por Id, obter página filtrada, editar, excluir.
- **`IHolidaySynchronizationService`** (usado pelo Worker — SDD-003): expõe uma única operação — sincronizar a partir da fonte externa.

Ambos dependem exclusivamente de `IHolidayRepository` (e, no caso da sincronização, também de `IExternalHolidayApiClient`), nunca de EF Core diretamente (ADR-001, ADR-003).

### Fluxo de criação manual (`IHolidayService.CreateAsync`)

1. Validar `Name` e `Date` (BR-001).
2. Verificar, via `IHolidayRepository.GetByNaturalKeyAsync(date, name)`, se já existe um registro com a mesma chave natural.
3. Se existir, a operação falha com um conflito (BR-003) — criação manual **não** é upsert; upsert é exclusivo do fluxo de sincronização (BR-005/BR-006, ver SDD-003).
4. Se não existir, persistir um novo `Holiday` com `IsManuallyModified = false` (o registro foi criado manualmente, mas nasce sem indicação de "já sincronizado e depois editado" — ver BR-004 para a semântica exata de quando a flag passa a `true`).

### Fluxo de edição manual (`IHolidayService.UpdateAsync`)

1. Obter o registro por `Id`. Se não existir, falhar (não encontrado).
2. Validar `Name` e `Date` dos novos valores (BR-001).
3. Aplicar as alterações e definir `IsManuallyModified = true` (BR-004), independentemente do valor anterior.
4. Persistir via `IHolidayRepository.UpdateAsync`.

### Fluxo de exclusão manual (`IHolidayService.DeleteAsync`)

1. Obter o registro por `Id`. Se não existir, falhar (não encontrado).
2. Remover permanentemente (BR-007) — sem soft-delete.

### Fluxo de consulta (`IHolidayService.GetByIdAsync` / `GetPagedAsync`)

- `GetByIdAsync`: retorna o registro pelo `Id` técnico, ou "não encontrado".
- `GetPagedAsync`: recebe um objeto de consulta conceitual (`HolidayQuery`) contendo página, tamanho de página, filtro opcional de nome e filtro opcional de data; delega a consulta ao `IHolidayRepository` (a execução real da consulta — SQL, índices — é responsabilidade de Infrastructure, SDD-002). Resultado ordenado de forma determinística (BR-008).

### Fluxo de sincronização (`IHolidaySynchronizationService.SynchronizeAsync`)

Recebe `syncYear` (int) como parâmetro explícito (ADR-004/ADR-005, Architecture Review) — o ano nunca é inferido implicitamente dentro de Application; quem determina o ano corrente (via relógio do sistema) é o Worker (SDD-003), que o repassa a cada chamada. Isso torna o caso de uso testável com um ano literal, sem necessidade de mockar relógio nesta camada.

Descrito em detalhe em **SDD-003** (Worker) o mapeamento do payload externo para o modelo resolvido usando `syncYear`. Em termos de Application, o fluxo é: obter a lista de feriados já resolvidos para `syncYear` (com data completa) via `IExternalHolidayApiClient`; para cada um, buscar por chave natural via `IHolidayRepository.GetByNaturalKeyAsync`; se não existir, inserir; se existir e `IsManuallyModified = false`, atualizar os campos descritivos (`Description`, `Legislation`, `Type`) — o `Name` e `Date` não mudam em uma atualização, pois são a própria chave natural usada para encontrar o registro; se existir e `IsManuallyModified = true`, não alterar nada (BR-005).

**Transição de ano confirmada (ADR-004, Architecture Review):** como cada chamada resolve apenas a ocorrência de `syncYear`, o mesmo `Name` produz uma chave natural diferente a cada ano civil (`Date` distinta), resultando em uma nova linha inserida a cada ano — não em uma atualização da linha do ano anterior. Isso é o comportamento correto e esperado, não um defeito, e não compromete a idempotência: reexecutar `SynchronizeAsync` com o mesmo `syncYear` continua idempotente (BR-002/BR-012).

## Components

- `Holiday` (entidade de domínio).
- `IHolidayRepository` (porta de persistência, Application).
- `IExternalHolidayApiClient` (porta de integração externa, Application) — DTO de retorno definido/detalhado em SDD-003.
- `HolidayQuery` (objeto de parâmetros de consulta paginada/filtrada).
- `PagedResult<Holiday>` (envelope de resultado paginado — total de registros, página atual, tamanho de página, itens).
- `IHolidayService` (serviço de aplicação para CRUD manual).
- `IHolidaySynchronizationService` (serviço de aplicação para sincronização).
- Exceções/erros de aplicação: `HolidayNotFoundError`, `HolidayNaturalKeyConflictError` (nomes conceituais; nomes físicos definidos na implementação).

## Data and Contracts

### Entidade `Holiday`

| Property | Type | Nullable | Notes |
|----------|------|----------|-------|
| `Id` | `int` | No | Gerado pelo banco (identity). Nunca definido pelo domínio antes da persistência. |
| `Date` | `DateOnly` | No | Data civil resolvida (com ano). Parte da chave natural. |
| `Name` | `string` | No | Mapeado do atributo externo `title`. Não vazio (BR-001). |
| `Description` | `string` | Yes | Mapeado do atributo externo `description`. |
| `Legislation` | `string` | Yes | Mapeado do atributo externo `legislation`. |
| `Type` | `string` | Yes | Mapeado do atributo externo `type` (ex.: `"feriado"`). |
| `IsManuallyModified` | `bool` | No | Default `false`. Definido `true` somente por `UpdateAsync` (BR-004). |

**Atributos do payload externo deliberadamente não persistidos:** `startTime`, `endTime` e `variableDates` (o mapa bruto). Justificativa: `startTime`/`endTime` são consistentemente vazios na fonte observada e representam um conceito de horário que ADR-007 exclui explicitamente da representação de data do feriado; persistir dois campos permanentemente vazios não atende a nenhum requisito funcional. `variableDates` é o mecanismo de **resolução** da data de feriados móveis (consumido durante o mapeamento do Worker, SDD-003, usando `syncYear`), não um atributo da ocorrência já resolvida — uma vez resolvida a `Date` para `syncYear`, o mapa de outros anos não descreve aquela linha específica. Esta é uma decisão de mapeamento de dados, não uma nova decisão arquitetural — consistente com DATA-001 (a tabela ainda contém os atributos funcionalmente relevantes retornados pela API para a ocorrência resolvida) e confirmada pela revisão arquitetural registrada em ADR-004/ADR-005/ADR-007.

### `HolidayQuery` (parâmetros de consulta — contrato conceitual de Application)

| Property | Type | Nullable | Notes |
|----------|------|----------|-------|
| `Page` | `int` | No | Base 1. Mínimo 1. |
| `PageSize` | `int` | No | Fixado em 5 conforme UI-002 (ver SDD-004 para validação/rejeição de outros valores). |
| `NameFilter` | `string` | Yes | Quando presente, aplica BR-009 (contains, case-insensitive). |
| `DateFilter` | `DateOnly` | Yes | Quando presente, aplica BR-010 (igualdade exata de data). |

### `PagedResult<Holiday>`

| Property | Type | Notes |
|----------|------|-------|
| `Items` | `IReadOnlyList<Holiday>` | Até `PageSize` itens. |
| `TotalCount` | `int` | Total de registros que satisfazem o filtro (antes da paginação). |
| `Page` | `int` | Eco da página solicitada. |
| `PageSize` | `int` | Eco do tamanho de página solicitado. |

### `IHolidayRepository` (porta conceitual)

- `Task<Holiday?> GetByIdAsync(int id, CancellationToken ct)`
- `Task<Holiday?> GetByNaturalKeyAsync(DateOnly date, string name, CancellationToken ct)`
- `Task<PagedResult<Holiday>> GetPagedAsync(HolidayQuery query, CancellationToken ct)`
- `Task AddAsync(Holiday holiday, CancellationToken ct)`
- `Task UpdateAsync(Holiday holiday, CancellationToken ct)`
- `Task DeleteAsync(Holiday holiday, CancellationToken ct)`

### `IHolidayService` (porta conceitual)

- `Task<Holiday> CreateAsync(string name, DateOnly date, string? description, string? legislation, string? type, CancellationToken ct)`
- `Task<Holiday?> GetByIdAsync(int id, CancellationToken ct)`
- `Task<PagedResult<Holiday>> GetPagedAsync(HolidayQuery query, CancellationToken ct)`
- `Task<Holiday> UpdateAsync(int id, string name, DateOnly date, string? description, string? legislation, string? type, CancellationToken ct)`
- `Task DeleteAsync(int id, CancellationToken ct)`

### `IHolidaySynchronizationService` (porta conceitual)

- `Task<SynchronizationResult> SynchronizeAsync(int syncYear, CancellationToken ct)` — `syncYear` é determinado pelo chamador (Worker, SDD-003) a partir do relógio do sistema, nunca inferido internamente por este serviço (ADR-004/ADR-005, Architecture Review). `SynchronizationResult` conceitual: contagem de inseridos, atualizados, protegidos (ignorados por edição manual) e não resolvidos — por ano ausente ou por formato de data inválido (ver SDD-003).

## Business Rules

- **BR-001**: Um `Holiday` não pode ser criado ou atualizado com `Name` vazio/ausente ou `Date` ausente.
- **BR-002**: A combinação `(Date, Name)` identifica unicamente um `Holiday`; não podem existir dois registros com a mesma combinação.
- **BR-003**: Criar um `Holiday` manualmente com `(Date, Name)` já existente deve falhar com conflito — a criação manual não sobrescreve um registro existente.
- **BR-004**: Editar um `Holiday` via `IHolidayService.UpdateAsync` sempre define `IsManuallyModified = true`, independentemente do valor anterior.
- **BR-005**: A sincronização (`IHolidaySynchronizationService`) nunca modifica um `Holiday` cujo `IsManuallyModified` seja `true`; apenas insere registros novos ou atualiza registros com `IsManuallyModified = false`.
- **BR-006**: A sincronização resolve a `Date` de cada feriado da fonte externa combinando o insumo bruto da fonte (`DD/MM` fixo, ou a entrada de `variableDates` correspondente) com o `syncYear` recebido explicitamente como parâmetro de `SynchronizeAsync` (ADR-004/ADR-005, Architecture Review) — nunca com um ano inferido implicitamente. Um feriado cuja data (fixa ou de `variableDates`) não possa ser resolvida para `syncYear` — por ausência de entrada para aquele ano ou por formato de data inválido — é ignorado nesse ciclo (não é inserido nem atualizado) e um aviso é registrado (detalhamento completo no nível do Worker em SDD-003 BR-002 a BR-004).
- **BR-007**: Excluir um `Holiday` remove o registro permanentemente; não há exclusão lógica (soft-delete).
- **BR-008**: Consultas paginadas retornam os resultados ordenados por `Date` ascendente e, em caso de empate, por `Name` ascendente, garantindo paginação determinística.
- **BR-009**: O filtro por nome (`NameFilter`) realiza correspondência parcial, sem diferenciar maiúsculas/minúsculas (`contains`, case-insensitive).
- **BR-010**: O filtro por data (`DateFilter`) realiza correspondência exata (igualdade de data, não intervalo).
- **BR-011**: A chave natural `(Date, Name)` é revalidada como correta após a resolução de ano: quando `syncYear` muda entre ciclos, o mesmo `Name` produz uma `Date` diferente, portanto uma nova linha é inserida (não uma atualização da linha do ano anterior) — comportamento confirmado, não um defeito (ADR-004, Architecture Review). A idempotência é preservada porque duas execuções com o **mesmo** `syncYear` sempre localizam e tratam o mesmo conjunto de linhas.

## Error Scenarios

| Scenario | Expected Behavior |
|----------|--------------------|
| `CreateAsync` com `Name` vazio ou `Date` não informada | Falha de validação (BR-001); nenhum registro é persistido. |
| `CreateAsync` com `(Date, Name)` já existente | Falha de conflito (BR-003); nenhum registro é persistido nem sobrescrito. |
| `UpdateAsync`/`DeleteAsync`/`GetByIdAsync` com `Id` inexistente | Retorno "não encontrado"; nenhuma alteração é realizada. |
| `UpdateAsync` com `Name` vazio ou `Date` não informada | Falha de validação (BR-001); registro original permanece inalterado. |
| Sincronização encontra registro com `IsManuallyModified = true` | Registro não é alterado (BR-005); contabilizado como "protegido" no resultado da sincronização. |
| Sincronização encontra feriado cuja data não pode ser resolvida para `syncYear` (ano ausente ou formato inválido) | Feriado ignorado neste ciclo (BR-006); contabilizado como "não resolvido"; demais feriados do ciclo não são afetados. |
| Sincronização é executada com um `syncYear` diferente do usado no ciclo anterior | Feriados existentes do ano anterior permanecem inalterados; novos registros são inseridos para o novo `syncYear` (BR-011) — não é tratado como erro. |

## Acceptance Criteria

- **AC-001**: Dado um `Name` vazio, quando `IHolidayService.CreateAsync` é chamado, então a operação falha com erro de validação e nenhum registro é persistido.
- **AC-002**: Dado um `Holiday` já persistido com `Date=2026-01-01, Name="Confraternização Universal"`, quando `CreateAsync` é chamado novamente com a mesma `Date` e `Name`, então a operação falha com conflito e a contagem total de registros não se altera.
- **AC-003**: Dado um `Holiday` persistido com `IsManuallyModified=false`, quando `IHolidayService.UpdateAsync` é chamado com sucesso, então o registro resultante possui `IsManuallyModified=true`.
- **AC-004**: Dado um `Holiday` persistido com `IsManuallyModified=true`, quando `IHolidaySynchronizationService.SynchronizeAsync` é executado e a fonte externa retorna a mesma chave natural com uma `Description` diferente, então o registro persistido permanece com a `Description` original (não sobrescrito).
- **AC-005**: Dado um `Holiday` persistido com `IsManuallyModified=false`, quando `SynchronizeAsync` é executado e a fonte externa retorna a mesma chave natural com uma `Description` diferente, então o registro persistido passa a refletir a nova `Description`.
- **AC-006**: Dado que não existe nenhum `Holiday` com `Date=2026-04-21, Name="Tiradentes"`, quando `SynchronizeAsync` processa um feriado da fonte com essa chave natural, então um novo registro é inserido com `IsManuallyModified=false`.
- **AC-007**: Dado um `Holiday` existente, quando `IHolidayService.DeleteAsync` é chamado com seu `Id`, então uma consulta subsequente por esse `Id` retorna "não encontrado".
- **AC-008**: Dado três `Holiday` com o mesmo `Name` e datas diferentes, quando `GetPagedAsync` é chamado sem filtros, então os resultados retornam ordenados por `Date` ascendente.
- **AC-009**: Dado um `Holiday` com `Name="Natal"`, quando `GetPagedAsync` é chamado com `NameFilter="natal"` (minúsculo), então o registro é retornado (correspondência case-insensitive).
- **AC-010**: Dado um feriado móvel cuja `variableDates` não contém entrada para `syncYear`, quando `SynchronizeAsync(syncYear, ...)` é executado, então nenhum registro é inserido/atualizado para esse feriado e o resultado da sincronização contabiliza esse item como não resolvido.
- **AC-011**: Dado um `Holiday` persistido com `Date=2026-12-25, Name="Natal"`, quando `SynchronizeAsync(2027, ...)` é executado e a fonte retorna o mesmo `Name` com `date="25/12"`, então um **novo** registro é inserido com `Date=2027-12-25, Name="Natal"`, e o registro de 2026 permanece inalterado (confirma BR-011 — transição de ano).
- **AC-012**: Dado que `SynchronizeAsync(2026, ...)` é executado duas vezes seguidas com o mesmo payload de origem, quando a segunda execução termina, então a contagem total de registros é idêntica à observada após a primeira execução (idempotência preservada para um mesmo `syncYear`).

## TDD Expectations

Testes deverão ser escritos antes da implementação para, no mínimo:

- Cada Business Rule (BR-001 a BR-011) isoladamente, no nível de Application, usando um fake/mock de `IHolidayRepository` (sem banco de dados real).
- Cada Acceptance Criterion (AC-001 a AC-012).
- O comportamento de ordenação determinística de `GetPagedAsync` (BR-008) com múltiplos empates de data.
- O comportamento de `IHolidaySynchronizationService.SynchronizeAsync(syncYear, ...)` para os casos de resolução de data (feriado fixo, feriado móvel resolvido, feriado móvel não resolvido por ano ausente, feriado não resolvido por formato inválido) usando um fake de `IExternalHolidayApiClient` — `syncYear` é sempre passado como um literal `int` nesses testes, sem necessidade de mockar relógio nesta camada (a determinação do ano é responsabilidade do Worker, SDD-003).
- O comportamento de transição de ano (AC-011) e idempotência dentro do mesmo ano (AC-012).

## Harness Evidence

- **HC-001**: Provar, via chamadas HTTP reais contra a API em execução (POST/PUT seguido de execução do Worker), que um `Holiday` editado manualmente não é sobrescrito por um ciclo de sincronização subsequente (prova AC-004 no nível de sistema montado). Execução detalhada em SDD-003/SDD-006.

## Dependencies

- Depende de: nenhum outro SDD (é a base de domínio/aplicação).
- É dependência de: SDD-002 (Infrastructure implementa `IHolidayRepository`), SDD-003 (Worker implementa/consome `IExternalHolidayApiClient` e `IHolidaySynchronizationService`), SDD-004 (API consome `IHolidayService`).
