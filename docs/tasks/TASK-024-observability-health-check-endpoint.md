# TASK-024 — Observability: Health Check Endpoint

## Status

VERIFIED

## Objective

Implementar `GET /health`, reportando o status de conectividade com o banco de dados.

## Why

Fornece um ponto de verificação determinístico para o Harness (HC-019/HC-007) e atende à decisão de observabilidade proporcional de ADR-010.

## Requirements

NFR-003

## SDD References

SDD-007
- BR-007
- AC-005
- AC-006

## ADR References

ADR-010 (Observability and Error Handling)

## Dependencies

TASK-023

## Scope

- Configurar `Microsoft.Extensions.Diagnostics.HealthChecks` verificando a conectividade com `HolidayHubDbContext`.
- Mapear `GET /health`: `200 OK` com `{"status":"Healthy"}` quando o banco está acessível; `503 Service Unavailable` com `{"status":"Unhealthy"}` caso contrário.

## Out of Scope

- Logging do Worker (TASK-025).
- Qualquer stack externa de observabilidade (explicitamente fora de escopo, ADR-010).

## TDD Cycle

### RED

Testes falham porque o endpoint ainda não existe: (a) com o banco acessível, `GET /health` retorna `200` com `{"status":"Healthy"}`; (b) com o banco inacessível (simulado, ex.: connection string inválida em um cenário de teste isolado), `GET /health` retorna `503` com `{"status":"Unhealthy"}`.

### GREEN

Configurar o health check mínimo para os testes passarem.

### REFACTOR

Nenhuma extração adicional necessária.

## Test Scenarios

- **TS-001**
  Given: o banco de dados de teste acessível.
  When: `GET /health` é chamado.
  Then: a resposta é `200` com `{"status":"Healthy"}` (AC-005).

- **TS-002**
  Given: uma instância da API configurada com uma connection string inválida/inacessível (cenário de teste isolado).
  When: `GET /health` é chamado.
  Then: a resposta é `503` com `{"status":"Unhealthy"}` (AC-006).

## Implementation Notes

- Nenhuma stack externa de observabilidade — apenas `Microsoft.Extensions.Diagnostics.HealthChecks` nativo (ADR-010).

## Expected Files

- `src/HolidayHub.Api/Program.cs` (modificado)
- `tests/HolidayHub.Api.Tests/HealthCheckEndpointTests.cs`

## Validation Commands

```
dotnet test tests/HolidayHub.Api.Tests
dotnet build
```

## Acceptance Checklist

- [x] TS-001 implementado e verde
- [x] TS-002 implementado e verde
- [x] build executado com sucesso
- [x] regressão dos testes existentes executada
- [x] nenhum requisito fora do escopo implementado

## Harness Impact

HC-019, HC-007 (execução em TASK-033).

## Completion Evidence

- arquivos criados/modificados;
- testes criados: TS-001, TS-002;
- resultado do RED/GREEN;
- resultado da regressão;
- comandos executados;
- commit sugerido.

## Handoff

Conclusão desbloqueia TASK-025 (Observability: Worker structured logging scenarios, em conjunto com TASK-014) e TASK-027 (Frontend: HolidayApiService, contrato HTTP agora completo e implementado).
