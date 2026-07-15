# TASK-012 — Infrastructure: External Holiday API Client (Raw Fetch)

## Status

VERIFIED

## Objective

Implementar a chamada HTTP e a desserialização do payload de `http://dadosbr.github.io/feriados/nacionais.json` para `ExternalHolidayDto`, sem ainda resolver datas.

## Why

É o primeiro passo concreto de INT-001 (consumir a API externa) e a base sobre a qual a resolução de data (TASK-013) e a resiliência (TASK-014) serão construídas.

## Requirements

INT-001

## SDD References

SDD-003
- External Payload Validation
- Data and Contracts → `ExternalHolidayDto`

## ADR References

ADR-005 (Worker Execution and External API Integration)

## Dependencies

TASK-001, TASK-003

## Scope

- Criar `ExternalHolidayDto` em `HolidayHub.Infrastructure` com as propriedades `Date`, `Title`, `Description`, `Legislation`, `Type`, `StartTime`, `EndTime`, `VariableDates` (conforme SDD-003 Data and Contracts).
- Implementar um Typed HttpClient (`ExternalHolidayApiClient`, registrado via `HttpClientFactory`) que busca o payload em `Worker:ExternalApi:BaseUrl` (default `http://dadosbr.github.io/feriados/nacionais.json`) e desserializa para `IReadOnlyList<ExternalHolidayDto>`.
- Testar usando um `HttpMessageHandler` fake retornando o JSON de exemplo derivado do payload real observado (feriado fixo e feriado móvel), sem chamada de rede real.

## Out of Scope

- Resolução de `DD/MM`/`variableDates` para `DateOnly` (TASK-013).
- Timeout/retry/tratamento de indisponibilidade (TASK-014).
- Implementação de `IExternalHolidayApiClient.GetResolvedHolidaysAsync` (interface de Application) — esta TASK apenas prepara a busca/desserialização bruta que a TASK-013 usará internamente.

## TDD Cycle

### RED

Teste falha porque o cliente HTTP/DTO ainda não existem: buscar o payload de exemplo (JSON com um feriado fixo e um feriado móvel, espelhando a amostra real) deve resultar em uma lista de `ExternalHolidayDto` com todos os campos corretamente desserializados, incluindo `VariableDates` como dicionário.

### GREEN

Implementar `ExternalHolidayDto` e o Typed HttpClient com a desserialização mínima necessária para o teste passar.

### REFACTOR

Nenhuma extração adicional necessária nesta TASK.

## Test Scenarios

- **TS-001**
  Given: um `HttpMessageHandler` fake que retorna o JSON de exemplo (um registro fixo como `{"date":"25/12","title":"Natal",...,"variableDates":{}}` e um registro móvel como `{"date":"","title":"Sexta-Feira da Paixão",...,"variableDates":{"2020":"10/04"}}`).
  When: o cliente busca e desserializa o payload.
  Then: a lista resultante contém dois `ExternalHolidayDto`, com `Date`, `Title`, `Description`, `Legislation`, `Type`, `StartTime`, `EndTime` e `VariableDates` corretamente populados para cada um.

## Implementation Notes

- Não persistir `StartTime`/`EndTime`/`VariableDates` além desta camada de DTO (SDD-001).
- O JSON de exemplo usado no teste deve refletir fielmente a estrutura observada no payload real (ver SDD-003 §"External Payload Validation") — não inventar campos adicionais.

## Expected Files

- `src/HolidayHub.Infrastructure/ExternalApi/ExternalHolidayDto.cs`
- `src/HolidayHub.Infrastructure/ExternalApi/ExternalHolidayApiClient.cs`
- `tests/HolidayHub.Infrastructure.Tests/ExternalHolidayApiClientFetchTests.cs`

## Validation Commands

```
dotnet test tests/HolidayHub.Infrastructure.Tests
dotnet build
```

## Acceptance Checklist

- [x] TS-001 implementado e verde
- [x] build executado com sucesso
- [x] regressão dos testes existentes executada
- [x] nenhum requisito fora do escopo implementado

## Harness Impact

None (contribuição indireta para HC-004, evidenciada apenas quando integrado em TASK-013/015).

## Completion Evidence

- arquivos criados/modificados;
- teste criado: TS-001;
- resultado do RED/GREEN;
- resultado da regressão;
- comandos executados;
- commit sugerido.

## Handoff

Conclusão desbloqueia TASK-013 (Infrastructure: external holiday date resolution mapping).
