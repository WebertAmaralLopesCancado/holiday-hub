# TASK-017 — API: POST /api/holidays

## Status

VERIFIED

## Objective

Expor a criação manual de feriados via `POST /api/holidays`, incluindo os status codes de sucesso, conflito e validação.

## Why

Resolve AQ-001 na prática: a API oferece CRUD completo, incluindo criação, conforme ADR-006.

## Requirements

FR-001

## SDD References

SDD-004
- BR-006
- BR-007
- BR-010
- AC-001
- AC-002
- AC-010

## ADR References

ADR-006 (Application Flow and API Contract Strategy)

## Dependencies

TASK-016

## Scope

- Implementar `POST /api/holidays` recebendo `CreateHolidayRequest` (`name`, `date` em `yyyy-MM-dd`, `description?`, `legislation?`, `type?`), chamando `IHolidayService.CreateAsync`.
- Sucesso: `201 Created` com cabeçalho `Location` apontando para `GET /api/holidays/{id}` e corpo `HolidayResponse` contendo o `id` gerado.
- Colisão de chave natural: `409 Conflict`.
- Validação falha (`name` vazio, `date` ausente/inválida): `400 Bad Request` (formato de erro detalhado será refinado em TASK-023; nesta TASK, usar o comportamento padrão de model validation do ASP.NET Core).

## Out of Scope

- `GET`, `PUT`, `DELETE` (TASKs seguintes).
- Formato final de Problem Details customizado (TASK-023) — usar o padrão do framework por ora.
- Swagger (TASK-022).

## TDD Cycle

### RED

Testes de integração (`WebApplicationFactory`) falham porque o endpoint ainda não existe: (a) `POST` com corpo válido deve retornar `201` com `Location` e `id`; (b) `POST` repetido com a mesma `(date, name)` deve retornar `409`; (c) `POST` com `name` vazio deve retornar `400`.

### GREEN

Implementar o endpoint e os DTOs mínimos para os testes passarem.

### REFACTOR

Extrair o mapeamento `CreateHolidayRequest`→parâmetros de `CreateAsync`→`HolidayResponse` para um método/perfil de mapeamento reutilizável pelas próximas TASKs de API.

## Test Scenarios

- **TS-001**
  Given: um corpo de requisição válido (`name`, `date`, etc.).
  When: `POST /api/holidays` é chamado.
  Then: a resposta é `201 Created`, com `Location` e `id` no corpo (AC-001).

- **TS-002**
  Given: um `Holiday` já criado com `(date, name)` específicos.
  When: `POST /api/holidays` é chamado novamente com a mesma `(date, name)`.
  Then: a resposta é `409 Conflict` (AC-002).

- **TS-003**
  Given: um corpo de requisição com `name=""`.
  When: `POST /api/holidays` é chamado.
  Then: a resposta é `400 Bad Request` identificando o campo `name` (AC-010).

## Implementation Notes

- Contrato de `HolidayResponse`/`CreateHolidayRequest` conforme SDD-004 Data and Contracts (campos e nulabilidade).
- Data trafega como string `yyyy-MM-dd` (ADR-007) — configurar o conversor de `DateOnly` no `System.Text.Json` se necessário.

## Expected Files

- `src/HolidayHub.Api/Controllers/HolidaysController.cs` (ou minimal API equivalente)
- `src/HolidayHub.Api/Contracts/HolidayResponse.cs`
- `src/HolidayHub.Api/Contracts/CreateHolidayRequest.cs`
- `tests/HolidayHub.Api.Tests/HolidaysCreateEndpointTests.cs`

## Validation Commands

```
dotnet test tests/HolidayHub.Api.Tests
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

HC-008 (execução em TASK-033).

## Completion Evidence

- arquivos criados/modificados;
- testes criados: TS-001 a TS-003;
- resultado do RED/GREEN;
- resultado da regressão;
- comandos executados;
- commit sugerido.

## Handoff

Conclusão desbloqueia TASK-018 (API: GET /api/holidays/{id}).
