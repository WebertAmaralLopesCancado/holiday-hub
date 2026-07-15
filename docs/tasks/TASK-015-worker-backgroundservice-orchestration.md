# TASK-015 — Worker: BackgroundService Orchestration

## Status

VERIFIED

## Objective

Implementar o `BackgroundService` do Worker: execução imediata no startup, ciclo periódico configurável, determinação de `syncYear` via relógio do sistema, chamada explícita a `IHolidaySynchronizationService.SynchronizeAsync(syncYear, ct)`, e encerramento cooperativo via `CancellationToken`.

## Why

É o processo de entrada que efetivamente aciona a sincronização automática (FR-005/INT-002/DATA-002) ponta a ponta, unindo Application (TASK-008), Infrastructure de persistência (TASK-009 a TASK-011) e Infrastructure de integração externa (TASK-012 a TASK-014).

## Requirements

FR-005, INT-002, DATA-002

## SDD References

SDD-003
- BR-001
- BR-002
- BR-009
- BR-013
- AC-001
- AC-002
- AC-009
- AC-011
- AC-012

## ADR References

ADR-005 (Worker Execution and External API Integration — Architecture Review)

## Dependencies

TASK-008, TASK-011, TASK-014

## Scope

- Criar `HolidaySyncWorker : BackgroundService` no projeto `HolidayHub.Worker`.
- No `ExecuteAsync`: executar uma sincronização imediatamente; determinar `syncYear` a partir de uma abstração de tempo testável (ex.: `TimeProvider`); chamar `IHolidaySynchronizationService.SynchronizeAsync(syncYear, stoppingToken)` (implementação real, não fake); aguardar `Worker:SyncIntervalHours` (default `24`) via `PeriodicTimer` antes de repetir.
- Configurar o `Program.cs` do Worker: DI de Application/Infrastructure, aplicação automática de migrations no startup (`Database.MigrateAsync()`, SDD-002 BR-002), leitura de configuração (`appsettings.json`).
- Garantir que `CancellationToken` interrompe cooperativamente uma espera ou execução em andamento, sem escrita parcial (reutilizando a garantia transacional de TASK-011).

## Out of Scope

- Endpoints HTTP (TASK-016 em diante).
- Logs estruturados detalhados por cenário (TASK-025 — esta TASK usa logging mínimo/placeholder apenas onde já exigido pelas TASKs anteriores).
- Health check (TASK-024).

## TDD Cycle

### RED

Testes falham porque `HolidaySyncWorker` ainda não existe: (a) ao iniciar o host, uma sincronização ocorre imediatamente, sem aguardar o intervalo; (b) com um `TimeProvider` fake fixado em 2026, `SynchronizeAsync` é chamado com `syncYear=2026`; (c) avançando o `TimeProvider` fake para 2027 entre dois ciclos, o segundo ciclo chama `SynchronizeAsync` com `syncYear=2027`; (d) sinalizar `CancellationToken` durante uma execução em andamento resulta em encerramento cooperativo sem lançar exceção não tratada.

### GREEN

Implementar `HolidaySyncWorker` com a lógica mínima descrita no Scope para os testes passarem, usando as implementações reais de `IHolidaySynchronizationService` (TASK-008), `IHolidayRepository` (TASK-010/011) e `IExternalHolidayApiClient` (TASK-012/013/014) via injeção de dependência.

### REFACTOR

Extrair a determinação de `syncYear` para um método/helper dedicado, mantendo os testes verdes.

## Test Scenarios

- **TS-001**
  Given: o host do Worker configurado com um `TimeProvider` fake e um `IHolidaySynchronizationService` real apontando para um banco de teste.
  When: o host inicia.
  Then: `SynchronizeAsync` é chamado imediatamente, antes de qualquer espera pelo intervalo configurado (AC-001).

- **TS-002**
  Given: `TimeProvider` fake fixado em `2026-06-01`.
  When: o ciclo inicial executa.
  Then: `SynchronizeAsync` é chamado com `syncYear=2026` (AC-011).

- **TS-003**
  Given: dois ciclos consecutivos, com o `TimeProvider` fake avançado de `2026-12-31` para `2027-01-01` entre eles.
  When: ambos os ciclos executam.
  Then: o primeiro usa `syncYear=2026` e o segundo `syncYear=2027` (AC-012).

- **TS-004**
  Given: um ciclo em andamento (ex.: aguardando uma chamada HTTP simulada com atraso).
  When: o `CancellationToken` do host é sinalizado.
  Then: a execução é cancelada cooperativamente, sem exceção não tratada propagada e sem escrita parcial (AC-009).

## Implementation Notes

- Determinação de `syncYear` via abstração de tempo testável (`TimeProvider`), nunca `DateTime.Now` direto no corpo do Worker (para permitir TS-002/TS-003).
- Migrations aplicadas automaticamente no startup (`Database.MigrateAsync()`), consistente com SDD-002 BR-002 — o mesmo mecanismo será replicado no Api (TASK-016).
- Intervalo (`Worker:SyncIntervalHours`) e configuração da API externa lidos de `appsettings.json`, nunca fixados em código (ADR-005).

## Expected Files

- `src/HolidayHub.Worker/HolidaySyncWorker.cs`
- `src/HolidayHub.Worker/Program.cs`
- `src/HolidayHub.Worker/appsettings.json`
- `tests/HolidayHub.Infrastructure.Tests/HolidaySyncWorkerTests.cs` (ou um novo projeto de teste dedicado ao Worker, se mais apropriado para o Codex)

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

HC-004, HC-005, HC-006 (execução real em TASK-033).

## Completion Evidence

- arquivos criados/modificados;
- testes criados: TS-001 a TS-004;
- resultado do RED/GREEN;
- resultado da regressão;
- comandos executados;
- commit sugerido.

## Handoff

Conclusão desbloqueia TASK-016 (API: bootstrap, DI wiring and startup migration) e TASK-025 (Observability: Worker structured logging scenarios, quando TASK-014 também estiver concluída).
