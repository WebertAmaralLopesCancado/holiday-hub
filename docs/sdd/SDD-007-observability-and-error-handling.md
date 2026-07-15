# SDD-007 — Observability and Error Handling

## Status

Approved for Task Decomposition

## Purpose

Especificar os cenários mínimos de log estruturado, o mapeamento de exceções/erros para o formato Problem Details, e o contrato do health check.

## Requirements

OPT-001, NFR-001, NFR-003

## Architecture Decisions

ADR-010 (Observability and Error Handling)

## Scope

- Cenários mínimos de log (Worker e API) e seus níveis.
- Middleware global de tratamento de exceções e formato Problem Details.
- Contrato do endpoint de health check.

## Out of Scope

- Qualquer stack externa de observabilidade (explicitamente rejeitada em ADR-010).
- Regras de negócio que originam os erros (definidas em SDD-001/SDD-003/SDD-004; este documento define apenas como esses erros são registrados/reportados).

## Design

### Logging estruturado

`ILogger<T>` é usado em Api, Worker e Infrastructure (ADR-010). Cada entrada de log inclui, no mínimo, o nome do componente de origem e os identificadores relevantes ao cenário (ex.: nome do feriado, tentativa de retry, `id` do recurso). Nenhuma ferramenta de agregação externa é usada — os logs são emitidos via os providers padrão do .NET (console/debug), configuráveis por `appsettings.json`.

### Tratamento global de exceções (API)

Um middleware de exceção global (`UseExceptionHandler` + `AddProblemDetails()`, ADR-010) captura qualquer exceção não tratada, registra um log de nível Error com o stack trace completo e um identificador de correlação (`traceId`), e retorna ao cliente uma resposta Problem Details genérica **sem** detalhes internos da exceção. Erros esperados de regra de negócio (não encontrado, conflito de chave natural, validação) são mapeados explicitamente para seus status codes (ver SDD-004) e **não** são tratados como falhas de sistema — não geram log de nível Error.

### Health check

`GET /health` verifica a conectividade com o banco de dados (via `Microsoft.Extensions.Diagnostics.HealthChecks`). Retorna `200 OK` com corpo indicando status saudável quando o banco está acessível, e `503 Service Unavailable` caso contrário. Este endpoint é o consumidor concreto de HC-019 (Harness) e de HC-007 (API rodando).

## Components

- Middleware global de exceção (`UseExceptionHandler`, `AddProblemDetails()`).
- Endpoint de health check (`MapHealthChecks("/health")`).
- Configuração de logging (`appsettings.json`, níveis por categoria).

## Data and Contracts

### Formato de erro (Problem Details, RFC 7807)

| Field | Type | Notes |
|-------|------|-------|
| `type` | `string` | URI identificando o tipo de erro (pode usar os valores padrão do RFC quando não houver um tipo customizado). |
| `title` | `string` | Resumo curto e estável do erro (ex.: `"Validation Failed"`, `"Resource Not Found"`, `"Holiday Already Exists"`). |
| `status` | `int` | Status HTTP correspondente. |
| `detail` | `string` | Mensagem legível descrevendo o erro específico. |
| `instance` | `string` | Caminho da requisição que originou o erro. |
| `traceId` | `string` | Identificador de correlação, incluído como extensão do Problem Details. |
| `errors` | `object` (somente em erros de validação) | Dicionário `campo -> mensagens[]`, no formato nativo de `ValidationProblemDetails` do ASP.NET Core. |

### Mapeamento exceção/resultado → status/log

| Scenario | HTTP Status | `title` | Log Level |
|----------|-------------|---------|-----------|
| Validação falhou (SDD-001 BR-001) | `400` | `"Validation Failed"` | Nenhum (esperado, não é falha de sistema). |
| Recurso não encontrado (SDD-001 BR-003 not-found path) | `404` | `"Resource Not Found"` | Nenhum. |
| Conflito de chave natural (SDD-001 BR-003) | `409` | `"Holiday Already Exists"` | Information (opcional, para auditoria). |
| Exceção não tratada | `500` | `"Internal Server Error"` | Error, com stack trace completo e `traceId`. |

### Health check — corpo de resposta

| Status | Body |
|--------|------|
| `200 OK` | `{ "status": "Healthy" }` |
| `503 Service Unavailable` | `{ "status": "Unhealthy" }` |

## Business Rules

- **BR-001**: Todo ciclo de sincronização (SDD-003) registra um log de Information ao iniciar e um log de Information ao concluir, incluindo as contagens de inseridos/atualizados/protegidos/não resolvidos.
- **BR-002**: Toda tentativa de retry por falha transitória (SDD-003 BR-010) registra um log de Warning identificando o número da tentativa.
- **BR-003**: Toda falha definitiva de sincronização (retries esgotados ou payload inválido, SDD-003 BR-011) registra um log de Error com a exceção correspondente.
- **BR-004**: Todo feriado móvel não resolvido (SDD-003 BR-004) registra um log de Warning identificando o nome do feriado e o ano ausente.
- **BR-005**: Exceções não tratadas na API são capturadas pelo middleware global, logadas em nível Error com `traceId`, e retornadas ao cliente como `500` Problem Details genérico, sem detalhes internos da exceção.
- **BR-006**: Falhas de validação e conflitos de regra de negócio (400/404/409) não geram log de nível Error — são resultados esperados do contrato da API, não falhas de sistema.
- **BR-007**: `GET /health` retorna `200`/`{"status":"Healthy"}` quando o banco está acessível, e `503`/`{"status":"Unhealthy"}` caso contrário.
- **BR-008**: Toda resposta de erro da API segue o formato Problem Details descrito em "Data and Contracts", incluindo `errors` para falhas de validação.

## Error Scenarios

| Scenario | Expected Behavior |
|----------|--------------------|
| Exceção inesperada durante uma requisição HTTP | `500` Problem Details genérico ao cliente; log de Error completo no servidor (BR-005). |
| Banco de dados inacessível durante o health check | `503`/`{"status":"Unhealthy"}` (BR-007). |
| Falha de validação em `POST`/`PUT` | `400` com `ValidationProblemDetails`; nenhum log de Error (BR-006). |

## Acceptance Criteria

- **AC-001**: Dado que um ciclo de sincronização é concluído com sucesso, quando ele termina, então um log de Information registra as contagens de inseridos/atualizados/protegidos/não resolvidos.
- **AC-002**: Dado que uma falha transitória ocorre e é retentada, quando cada tentativa acontece, então um log de Warning registra o número da tentativa.
- **AC-003**: Dado que todas as tentativas de retry se esgotam, quando o ciclo termina, então um log de Error com a exceção é registrado e nenhum dado é persistido.
- **AC-004**: Dado que a API lança uma exceção não tratada, quando o middleware global a processa, então o cliente recebe `500` com Problem Details genérico (sem detalhes internos) e o log do servidor contém a exceção completa.
- **AC-005**: Dado que o banco de dados está acessível, quando `GET /health` é chamado, então a resposta é `200` com `{"status":"Healthy"}`.
- **AC-006**: Dado que o banco de dados está inacessível (simulado em teste), quando `GET /health` é chamado, então a resposta é `503` com `{"status":"Unhealthy"}`.
- **AC-007**: Dado que uma falha de validação ocorre em `POST`/`PUT`, quando a resposta é retornada, então o corpo é um `ValidationProblemDetails` com um dicionário `errors`, e nenhum log de nível Error é gerado para esse cenário.

## TDD Expectations

Testes deverão ser escritos antes da implementação para:

- Verificação de presença/nível dos logs mínimos (BR-001 a BR-004) usando um logger de teste (test double) capturando entradas emitidas.
- Comportamento do middleware global de exceção via `WebApplicationFactory` (AC-004), incluindo a ausência de detalhes internos no corpo da resposta.
- Comportamento do health check com banco acessível (AC-005) e inacessível (AC-006), este último simulado (ex.: connection string inválida em um cenário de teste isolado).
- Ausência de log de Error para os cenários de validação/conflito/não encontrado (AC-007), garantindo que BR-006 não regrida silenciosamente.

## Harness Evidence

- **HC-019**: Provar que `GET /health` reporta status saudável enquanto as dependências (banco de dados) estão disponíveis.

## Dependencies

- Depende de: SDD-001 (origem dos resultados de negócio a mapear), SDD-003 (cenários de log do Worker), SDD-004 (status codes que este documento detalha em formato Problem Details).
- É dependência de: SDD-006 (HC-019 consolidado no catálogo mestre de Harness).
