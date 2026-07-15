# TASK-014 — Infrastructure: External API HTTP Resilience

## Status

VERIFIED

## Objective

Aplicar timeout e retry com backoff exponencial ao cliente da API externa, e definir o comportamento de falha de payload inteiro (aborto do ciclo sem persistir dados parciais).

## Why

A API externa é uma dependência não confiável quanto à disponibilidade (ADR-005); sem resiliência, uma falha transitória interromperia a sincronização automática (FR-005/INT-002) desnecessariamente.

## Requirements

INT-001, INT-002, OPT-001

## SDD References

SDD-003
- BR-010
- BR-011
- BR-012
- AC-006
- AC-007
- AC-008

## ADR References

ADR-005 (Worker Execution and External API Integration)

## Dependencies

TASK-013

## Scope

- Configurar o Typed HttpClient (`ExternalHolidayApiClient`, TASK-012) com timeout de `Worker:ExternalApi:TimeoutSeconds` (default `10`) via `Microsoft.Extensions.Http.Resilience`.
- Configurar retry com backoff exponencial: `Worker:ExternalApi:MaxRetryAttempts` (default `3`) tentativas, base `Worker:ExternalApi:RetryBackoffSeconds` (default `2`).
- Garantir que, esgotadas as tentativas, ou se o corpo da resposta não for um JSON válido no formato esperado (array de objetos), a operação lança uma exceção específica de "falha de payload" sem que nenhum dado tenha sido persistido — a distinção entre esta falha e a falha de resolução de registro individual (TASK-013) deve ficar clara no tipo/mensagem da exceção.

## Out of Scope

- Circuit Breaker (rejeitado explicitamente por ADR-005 — não implementar).
- Orquestração do Worker (TASK-015).
- Qualquer persistência (esta TASK trata apenas do cliente HTTP).

## TDD Cycle

### RED

Testes falham porque a resiliência ainda não está configurada: (a) uma sequência de respostas HTTP 500 (mais do que o máximo de tentativas) deve resultar em uma exceção de falha de payload/comunicação após o número configurado de tentativas; (b) uma resposta que nunca chega dentro do timeout configurado deve resultar na mesma exceção após esgotar o timeout; (c) uma resposta HTTP 200 com corpo que não é um JSON válido no formato esperado deve resultar na mesma exceção, sem tentativas de retry adicionais (não é uma falha transitória).

### GREEN

Configurar `Microsoft.Extensions.Http.Resilience` no registro do Typed HttpClient com os parâmetros mínimos para os testes passarem.

### REFACTOR

Extrair os valores de configuração (timeout, tentativas, backoff) para uma classe de opções fortemente tipada, mantendo os testes verdes.

## Test Scenarios

- **TS-001**
  Given: um `HttpMessageHandler` fake que sempre retorna HTTP 500.
  When: o cliente busca o payload.
  Then: após `MaxRetryAttempts` tentativas, uma exceção de falha é lançada (AC-006).

- **TS-002**
  Given: um `HttpMessageHandler` fake que nunca responde dentro do timeout configurado.
  When: o cliente busca o payload.
  Then: a chamada é interrompida pelo timeout e tentativas de retry ocorrem até o máximo configurado (AC-007).

- **TS-003**
  Given: um `HttpMessageHandler` fake que retorna HTTP 200 com corpo `"not a json array"`.
  When: o cliente busca o payload.
  Then: uma exceção de falha de payload é lançada, sem retries adicionais (AC-008).

## Implementation Notes

- Circuit Breaker não é implementado (rejeitado por ADR-005 — volume de chamadas não justifica).
- Esta é uma falha de **payload inteiro**, distinta da falha de **resolução de registro individual** de TASK-013 — ambas devem ser distinguíveis pelo código que orquestra o ciclo (Worker, TASK-015).

## Expected Files

- `src/HolidayHub.Infrastructure/ExternalApi/ExternalHolidayApiClient.cs` (modificado)
- `src/HolidayHub.Infrastructure/ExternalApi/ExternalApiOptions.cs`
- `src/HolidayHub.Infrastructure/ExternalApi/ExternalHolidaySyncException.cs` (ou nome equivalente para a falha de payload)
- `tests/HolidayHub.Infrastructure.Tests/ExternalHolidayApiClientResilienceTests.cs`

## Validation Commands

```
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

None (comportamento verificado indiretamente via HC-004 quando integrado ao Worker, TASK-015/033).

## Completion Evidence

- arquivos criados/modificados;
- testes criados: TS-001 a TS-003;
- resultado do RED/GREEN;
- resultado da regressão;
- comandos executados;
- commit sugerido.

## Handoff

Conclusão desbloqueia TASK-015 (Worker: BackgroundService orchestration).
