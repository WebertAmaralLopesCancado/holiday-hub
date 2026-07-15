# TASK-011 — Infrastructure: Transactional Synchronization Batch

## Status

VERIFIED

## Objective

Garantir que as escritas de um único ciclo de sincronização sejam aplicadas dentro de uma única transação de banco de dados, com rollback completo em caso de falha.

## Why

Sem essa garantia, uma falha no meio de um lote de sincronização poderia deixar dados parcialmente escritos, violando a consistência exigida por DATA-002 e comprometendo a idempotência já garantida em Application (TASK-008).

## Requirements

DATA-002, NFR-004

## SDD References

SDD-002
- BR-004
- AC-004

## ADR References

ADR-003 (Persistence Strategy), ADR-005 (Worker Execution and External API Integration)

## Dependencies

TASK-010

## Scope

- Prover um mecanismo (ex.: escopo de transação do `HolidayHubDbContext`, ou um método de repositório que aceite um lote de operações) que permita a quem orquestra a sincronização (mais tarde, o Worker/TASK-015) executar múltiplas inserções/atualizações dentro de uma única transação.
- Testar que uma falha simulada no meio de um lote (ex.: violação de constraint única forçada no N-ésimo item) resulta em rollback completo — nenhuma escrita do lote permanece no banco.

## Out of Scope

- Orquestração real do ciclo de sincronização a partir do payload externo (TASK-013/015).
- Qualquer lógica de resolução de data (TASK-013).

## TDD Cycle

### RED

Teste falha porque o mecanismo transacional ainda não existe: executar um lote de operações onde a N-ésima falha (ex.: chave natural duplicada) deve resultar em zero registros persistidos daquele lote, incluindo os que teriam sido válidos antes da falha.

### GREEN

Implementar o mecanismo transacional mínimo (transação explícita envolvendo todas as operações do lote) para que o teste acima passe.

### REFACTOR

Simplificar a API exposta para o chamador (Worker), mantendo o teste verde.

## Test Scenarios

- **TS-001**
  Given: um lote de 3 operações de escrita, onde a 2ª operação viola a constraint única `(Date, Name)`.
  When: o lote é executado dentro do mecanismo transacional.
  Then: nenhuma das 3 operações permanece persistida (rollback completo), incluindo a 1ª que seria válida isoladamente (AC-004).

## Implementation Notes

- Este mecanismo é consumido pelo Worker (TASK-015) para envolver o processamento de um `syncYear` inteiro; a decisão de "qual escopo compõe um lote" é a lista de feriados resolvidos para aquele ciclo (SDD-003).
- Não introduzir um padrão de Unit of Work genérico adicional além do necessário para esta garantia — mantenha simples (ADR-003, evitar overengineering).

## Expected Files

- `src/HolidayHub.Infrastructure/Persistence/HolidayRepository.cs` (modificado, ou uma classe de escopo transacional dedicada)
- `tests/HolidayHub.Infrastructure.Tests/SynchronizationTransactionTests.cs`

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

HC-004 (contribui), HC-005 (contribui) — execução em TASK-033.

## Completion Evidence

- arquivos criados/modificados;
- teste criado: TS-001;
- resultado do RED/GREEN;
- resultado da regressão;
- comandos executados;
- commit sugerido.

## Handoff

Conclusão desbloqueia TASK-012 (Infrastructure: external holiday API client, raw fetch).
