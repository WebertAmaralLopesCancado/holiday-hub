# SDD-004 — API HTTP

## Status

Approved for Task Decomposition

## Purpose

Especificar os contratos HTTP concretos (rotas, DTOs, query parameters, status codes) da API de gerenciamento de feriados, sobre os serviços de aplicação definidos em SDD-001.

## Requirements

FR-001, FR-002, FR-003, FR-004, UI-002, UI-005, UI-006, NFR-006, INT-003, OPT-003

## Architecture Decisions

ADR-006 (Application Flow and API Contract Strategy), ADR-007 (Date Representation), ADR-010 (Observability and Error Handling — formato de erro)

## Scope

- Rotas HTTP para CRUD completo de `Holiday`.
- DTOs de request/response.
- Query parameters de paginação e filtro (nome, data).
- Mapeamento de status HTTP por cenário, incluindo o formato de erro (Problem Details, detalhado em SDD-007).

## Out of Scope

- Regras de negócio em si (definidas em SDD-001; esta especificação apenas expõe essas regras via HTTP e define os status codes correspondentes).
- Implementação do middleware global de exceção e do health check (SDD-007).
- Interface Angular consumidora (SDD-005).

## Design

### Rotas

| Method | Route | Purpose |
|--------|-------|---------|
| `POST` | `/api/holidays` | Criar um feriado manualmente (SDD-001 `IHolidayService.CreateAsync`). |
| `GET` | `/api/holidays` | Listar feriados, paginado e filtrável (SDD-001 `IHolidayService.GetPagedAsync`). |
| `GET` | `/api/holidays/{id}` | Obter um feriado por Id (SDD-001 `IHolidayService.GetByIdAsync`). |
| `PUT` | `/api/holidays/{id}` | Editar um feriado existente (SDD-001 `IHolidayService.UpdateAsync`). |
| `DELETE` | `/api/holidays/{id}` | Excluir um feriado (SDD-001 `IHolidayService.DeleteAsync`). |

### Paginação e filtros (`GET /api/holidays`)

Query parameters, todos opcionais:

- `page` (int, default `1`) — página solicitada, base 1.
- `pageSize` (int, default `5`) — tamanho de página (UI-002 exige 5 por página; o parâmetro permanece configurável pelo cliente para flexibilidade de consumo da API, mas o frontend do HolidayHub sempre solicitará `5`, ver SDD-005).
- `name` (string) — filtro por nome, correspondência parcial case-insensitive (SDD-001 BR-009).
- `date` (string, `yyyy-MM-dd`) — filtro por data exata (SDD-001 BR-010).

### Ausência de resultados

Uma lista vazia (tabela vazia, ou filtro sem correspondências) é uma resposta bem-sucedida, não um erro: `200 OK` com `items: []` e `totalCount: 0` (resolve AQ-013 no nível de contrato — o tratamento visual do estado vazio é responsabilidade do frontend, SDD-005).

### Erros

Todas as respostas de erro seguem o formato RFC 7807 Problem Details, produzido pelo middleware global de exceção definido em SDD-007. Esta especificação define apenas o status code esperado por cenário (ver "Error Scenarios").

### Consumo pelo frontend (INT-003)

Os contratos definidos nesta especificação (rotas, DTOs, query parameters, status codes) são exatamente os consumidos pelo frontend Angular (SDD-005) — o frontend não acessa o banco de dados nem a API externa diretamente, apenas esta API.

### Documentação da API (OPT-003, diferencial opcional)

A API expõe documentação OpenAPI/Swagger usando o suporte nativo do ASP.NET Core (geração de documento OpenAPI + UI Swagger), habilitado ao menos em ambiente de desenvolvimento. Isso não é uma nova decisão arquitetural — apenas a ativação de um recurso já nativo do framework para atender ao diferencial opcional citado no documento fonte.

## Components

- Endpoints HTTP (controllers ou minimal API — decisão de implementação, não arquitetural).
- DTOs: `HolidayResponse`, `PagedHolidayResponse`, `CreateHolidayRequest`, `UpdateHolidayRequest`.
- Mapeamento entre DTOs e a entidade `Holiday`/`HolidayQuery` (SDD-001).

## Data and Contracts

### `HolidayResponse`

| Field | Type | Nullable | Notes |
|-------|------|----------|-------|
| `id` | `int` | No | |
| `date` | `string` | No | Formato `yyyy-MM-dd` (ADR-007). |
| `name` | `string` | No | |
| `description` | `string` | Yes | |
| `legislation` | `string` | Yes | |
| `type` | `string` | Yes | |
| `isManuallyModified` | `bool` | No | |

### `PagedHolidayResponse`

| Field | Type | Notes |
|-------|------|-------|
| `items` | `HolidayResponse[]` | Até `pageSize` itens. |
| `totalCount` | `int` | Total de registros que satisfazem o filtro. |
| `page` | `int` | Eco da página solicitada. |
| `pageSize` | `int` | Eco do tamanho de página solicitado. |

### `CreateHolidayRequest` / `UpdateHolidayRequest`

| Field | Type | Nullable | Notes |
|-------|------|----------|-------|
| `name` | `string` | No | Obrigatório, não vazio (SDD-001 BR-001). |
| `date` | `string` | No | Formato `yyyy-MM-dd`, obrigatório (SDD-001 BR-001). |
| `description` | `string` | Yes | |
| `legislation` | `string` | Yes | |
| `type` | `string` | Yes | |

## Business Rules

- **BR-001**: `pageSize` assume `5` quando omitido (UI-002).
- **BR-002**: `pageSize` é limitado a um máximo (ex.: `50`) para evitar respostas excessivamente grandes; valores acima do máximo são reduzidos ao máximo, não rejeitados.
- **BR-003**: `page` assume `1` quando omitido; valores menores que `1` resultam em `400 Bad Request`.
- **BR-004**: `date` (query parameter), quando fornecido, deve estar no formato `yyyy-MM-dd`; formato inválido resulta em `400 Bad Request`.
- **BR-005**: `GET /api/holidays` sem correspondências (tabela vazia ou filtro sem resultados) retorna `200 OK` com `items: []` e `totalCount: 0` — nunca `404`.
- **BR-006**: `POST /api/holidays` bem-sucedido retorna `201 Created` com cabeçalho `Location` apontando para `GET /api/holidays/{id}` do recurso criado.
- **BR-007**: `POST /api/holidays` com colisão de chave natural (SDD-001 BR-003) retorna `409 Conflict`.
- **BR-008**: `GET /api/holidays/{id}`, `PUT /api/holidays/{id}` e `DELETE /api/holidays/{id}` com `id` inexistente retornam `404 Not Found`.
- **BR-009**: Toda resposta de erro usa o formato Problem Details (RFC 7807), definido globalmente em SDD-007.
- **BR-010**: Falha de validação (ex.: `name` vazio, `date` ausente/inválida) em `POST`/`PUT` retorna `400 Bad Request` no formato `ValidationProblemDetails` nativo do ASP.NET Core, identificando o(s) campo(s) inválido(s).

## Error Scenarios

| Scenario | HTTP Status | Body |
|----------|-------------|------|
| `POST`/`PUT` com `name` vazio ou `date` ausente/inválida | `400 Bad Request` | `ValidationProblemDetails` com o campo inválido. |
| `POST` colidindo com chave natural existente | `409 Conflict` | Problem Details descrevendo o conflito. |
| `GET`/`PUT`/`DELETE` com `id` inexistente | `404 Not Found` | Problem Details. |
| `GET /api/holidays` com `page < 1` | `400 Bad Request` | Problem Details. |
| `GET /api/holidays` com `date` em formato inválido | `400 Bad Request` | Problem Details. |
| Exceção não tratada (erro inesperado) | `500 Internal Server Error` | Problem Details genérico (SDD-007). |

## Acceptance Criteria

- **AC-001**: Dado um corpo de requisição válido, quando `POST /api/holidays` é chamado, então a resposta é `201 Created`, com cabeçalho `Location` e corpo contendo o `id` gerado.
- **AC-002**: Dado um corpo de requisição cuja `(date, name)` já existe, quando `POST /api/holidays` é chamado, então a resposta é `409 Conflict`.
- **AC-003**: Dada uma tabela `Holidays` vazia, quando `GET /api/holidays` é chamado, então a resposta é `200 OK` com `items: []` e `totalCount: 0`.
- **AC-004**: Dados 12 feriados persistidos, quando `GET /api/holidays?page=2` é chamado (sem `pageSize`), então a resposta contém exatamente 5 itens e `totalCount: 12`.
- **AC-005**: Dado um feriado persistido com `name="Natal"`, quando `GET /api/holidays?name=natal` é chamado, então a resposta inclui esse feriado.
- **AC-006**: Dado um feriado persistido com `date=2026-12-25`, quando `GET /api/holidays?date=2026-12-25` é chamado, então a resposta inclui exatamente esse feriado e exclui os demais.
- **AC-007**: Dado um `id` inexistente, quando `GET /api/holidays/{id}` é chamado, então a resposta é `404 Not Found`.
- **AC-008**: Dado um feriado existente, quando `PUT /api/holidays/{id}` é chamado com dados válidos, então a resposta é `200 OK` com `isManuallyModified: true` no corpo retornado.
- **AC-009**: Dado um feriado existente, quando `DELETE /api/holidays/{id}` é chamado, então a resposta é `204 No Content`, e uma chamada subsequente `GET /api/holidays/{id}` retorna `404`.
- **AC-010**: Dado um corpo de requisição com `name` vazio, quando `POST`/`PUT` é chamado, então a resposta é `400 Bad Request` identificando o campo `name`.

## TDD Expectations

Testes de integração de API (`WebApplicationFactory`, ADR-009) deverão ser escritos antes da implementação para cada Acceptance Criterion (AC-001 a AC-010) acima, exercitando o pipeline HTTP completo (roteamento, model binding, serialização) contra um banco SQLite de teste isolado.

## Harness Evidence

- **HC-007**: Provar que o processo da API inicia e responde a uma requisição HTTP real dentro de um timeout razoável.
- **HC-008**: Provar, via chamada HTTP real, que `POST /api/holidays` cria um registro recuperável em seguida via `GET`.
- **HC-009**: Provar, via chamada HTTP real, que `GET /api/holidays/{id}` retorna um registro previamente sincronizado ou criado.
- **HC-010**: Provar, via chamada HTTP real, que `PUT /api/holidays/{id}` atualiza um registro e o resultado reflete `isManuallyModified: true`.
- **HC-011**: Provar, via chamada HTTP real, que `DELETE /api/holidays/{id}` remove um registro e uma consulta subsequente retorna `404`.
- **HC-012**: Provar, via chamada HTTP real, que `GET /api/holidays?name=...` retorna apenas os registros correspondentes.
- **HC-013**: Provar, via chamada HTTP real, que `GET /api/holidays?date=...` retorna apenas os registros correspondentes.
- **HC-014**: Provar, via chamada HTTP real, que `GET /api/holidays` sem `pageSize` retorna exatamente 5 itens por página (UI-002).

## Dependencies

- Depende de: SDD-001 (`IHolidayService`, `HolidayQuery`, `PagedResult<Holiday>`).
- Depende de: SDD-007 (formato de erro Problem Details, tratamento global de exceção).
- É dependência de: SDD-005 (frontend consome estes contratos).
