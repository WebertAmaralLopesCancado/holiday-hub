# TASK-025 — Observability: Worker Structured Logging Scenarios

## Status

VERIFIED

## Objective

Adicionar os logs estruturados mínimos exigidos para o ciclo de sincronização do Worker: início/conclusão, retry, falha definitiva e feriado não resolvido.

## Why

Atende OPT-001 (diferencial de boas práticas — logs) e prepara a evidência observável que o Harness (HC-006) exige para provar que falhas de resolução individual são tratadas sem derrubar o processo.

## Requirements

OPT-001

## SDD References

SDD-007
- BR-001
- BR-002
- BR-003
- BR-004
- AC-001
- AC-002
- AC-003

## ADR References

ADR-010 (Observability and Error Handling)

## Dependencies

TASK-015, TASK-014

## Scope

- Adicionar log de nível Information ao iniciar e ao concluir um ciclo de sincronização, incluindo as contagens de inseridos/atualizados/protegidos/não resolvidos (`SynchronizationResult`, TASK-008).
- Adicionar log de nível Warning a cada tentativa de retry por falha transitória (TASK-014), identificando o número da tentativa.
- Adicionar log de nível Error quando as tentativas de retry se esgotam ou o payload é inválido (TASK-014), com a exceção correspondente.
- Adicionar log de nível Warning para cada feriado não resolvido (TASK-013), identificando `Name`/`Title` e o motivo.

## Out of Scope

- Logs da API (já cobertos por TASK-023, exceções não tratadas).
- Qualquer stack externa de observabilidade.

## TDD Cycle

### RED

Testes falham porque os logs ainda não são emitidos: usando um logger de teste (test double) que captura entradas, executar um ciclo de sincronização bem-sucedido e verificar a entrada de Information com as contagens corretas; simular uma falha transitória retentada e verificar a entrada de Warning por tentativa; simular o esgotamento de tentativas e verificar a entrada de Error; simular um feriado não resolvido e verificar a entrada de Warning correspondente.

### GREEN

Adicionar as chamadas de `ILogger` mínimas nos pontos já existentes (`HolidaySyncWorker`, `ExternalHolidayApiClient`, `HolidayDateResolver`) para os testes passarem.

### REFACTOR

Padronizar as mensagens de log (formato consistente), mantendo os testes verdes.

## Test Scenarios

- **TS-001**
  Given: um ciclo de sincronização bem-sucedido processando um lote com 1 inserção, 1 atualização, 1 protegido e 1 não resolvido.
  When: o ciclo conclui.
  Then: um log de Information registra essas quatro contagens (AC-001).

- **TS-002**
  Given: uma falha transitória retentada 2 vezes antes de suceder.
  When: o cliente HTTP executa as tentativas.
  Then: dois logs de Warning são registrados, um por tentativa (AC-002).

- **TS-003**
  Given: todas as tentativas de retry esgotadas.
  When: o ciclo termina em falha.
  Then: um log de Error com a exceção é registrado (AC-003).

- **TS-004**
  Given: um feriado móvel sem entrada de `variableDates` para o `syncYear` corrente.
  When: a resolução de data processa esse item.
  Then: um log de Warning identifica o `Title` e o motivo.

## Implementation Notes

- Falhas de validação/conflito/não encontrado na API não geram log de Error (SDD-007 BR-006) — esta TASK trata apenas dos cenários do Worker listados acima.

## Expected Files

- `src/HolidayHub.Worker/HolidaySyncWorker.cs` (modificado)
- `src/HolidayHub.Infrastructure/ExternalApi/ExternalHolidayApiClient.cs` (modificado)
- `src/HolidayHub.Infrastructure/ExternalApi/HolidayDateResolver.cs` (modificado)
- `tests/HolidayHub.Infrastructure.Tests/WorkerLoggingScenariosTests.cs`

## Validation Commands

```
dotnet test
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

HC-006 (contribui — execução em TASK-033).

## Completion Evidence

- arquivos criados/modificados;
- testes criados: TS-001 a TS-004;
- resultado do RED/GREEN;
- resultado da regressão;
- comandos executados;
- commit sugerido.

## Handoff

Conclusão contribui como pré-requisito para TASK-033 (Harness), junto com as demais TASKs de Frontend.
