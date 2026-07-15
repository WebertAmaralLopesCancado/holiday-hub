# HolidayHub Architecture Decision Records

## ADR Index

| ADR | Decision | Status | Requirements | Ambiguities |
|-----|----------|--------|--------------|-------------|
| [ADR-001](ADR-001-solution-architecture-and-project-boundaries.md) | Solution Architecture and Project Boundaries | Accepted | FR-001, FR-002, FR-003, FR-004, FR-005, INT-003, NFR-002, NFR-003, NFR-007 | None |
| [ADR-002](ADR-002-domain-model-approach.md) | Domain Model Approach | Accepted | FR-001, DATA-001 | None |
| [ADR-003](ADR-003-persistence-strategy.md) | Persistence Strategy | Accepted | DATA-001, DATA-002, DEL-002, NFR-004 | None |
| [ADR-004](ADR-004-holiday-identity-and-synchronization.md) | Holiday Identity and Synchronization Strategy | Accepted | FR-001, FR-003, FR-005, DATA-001, DATA-002 | AQ-003, AQ-004, AQ-007 |
| [ADR-005](ADR-005-worker-execution-and-external-integration.md) | Worker Execution and External API Integration | Accepted | FR-005, INT-001, INT-002, DATA-002, OPT-001 | AQ-002, AQ-005, AQ-006 |
| [ADR-006](ADR-006-application-flow-and-api-contract-strategy.md) | Application Flow and API Contract Strategy | Accepted | FR-001, FR-002, FR-003, FR-004, UI-002, UI-005, UI-006 | AQ-001, AQ-008, AQ-009, AQ-010 |
| [ADR-007](ADR-007-date-representation.md) | Date Representation | Accepted | DATA-001, FR-001, UI-002, UI-006 | AQ-011 |
| [ADR-008](ADR-008-frontend-architecture.md) | Frontend Architecture | Accepted | UI-001, UI-002, UI-003, UI-004, UI-005, UI-006, NFR-005 | AQ-012, AQ-013 |
| [ADR-009](ADR-009-testing-and-harness-strategy.md) | Testing and Harness Strategy | Accepted | OPT-002, NFR-001, NFR-005 | None |
| [ADR-010](ADR-010-observability-and-error-handling.md) | Observability and Error Handling | Accepted | OPT-001, NFR-001, NFR-003 | None |

## Architecture Principles

Princípios confirmados pelos ADRs acima:

- **Pragmatic Clean Architecture** — Domain/Application/Infrastructure separados por direção de dependência, proporcional ao compartilhamento de regras entre API e Worker (ADR-001), sem camadas adicionais não justificadas.
- **DDD proporcional, não cerimonial** — uma única entidade de domínio, sem Value Objects, Aggregate Root formal ou Domain Events (ADR-002).
- **Dependency direction toward Domain/Application** — Infrastructure implementa portas definidas em Application; Api e Worker dependem de Application/Infrastructure, nunca o inverso (ADR-001, ADR-003).
- **Persistência real e verificável** — SQLite real (nunca o provider EF Core InMemory), tanto em produção quanto em testes de integração (ADR-003, ADR-009).
- **Sincronização idempotente com precedência de edição manual** — upsert por chave natural (Data + Nome), protegendo registros editados manualmente contra sobrescrita automática (ADR-004).
- **Resiliência proporcional ao volume real de chamadas** — retry via `Microsoft.Extensions.Http.Resilience`, sem Circuit Breaker (ADR-005).
- **Sem barramento de mensagens em processo** — serviços de aplicação diretos, sem CQRS nem MediatR (ADR-006).
- **Backend como fonte da verdade para consulta de dados** — paginação e filtros são responsabilidade do backend, não do frontend (ADR-006).
- **Datas como valores civis agnósticos de fuso horário** — `DateOnly` de ponta a ponta, sem conversão de timezone (ADR-007).
- **Frontend sem gerenciamento de estado global** — Angular standalone components + Signals, sem NgRx (ADR-008).
- **TDD** — cada camada de produção possui uma estratégia de teste correspondente, com fidelidade priorizada sobre velocidade em testes de Infrastructure/API (ADR-009).
- **Verificação executável (Harness) distinta de testes automatizados** — o Harness prova que o sistema montado funciona de ponta a ponta como caixa-preta, complementando (não substituindo) os testes de unidade/integração (ADR-009).
- **Observabilidade nativa e proporcional** — `ILogger`, Problem Details e health checks nativos do .NET 8, sem stack externa (ADR-010).
