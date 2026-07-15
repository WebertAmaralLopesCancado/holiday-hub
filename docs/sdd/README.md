# HolidayHub Software Design Documents

## SDD Index

| SDD | Title | Status | Requirements | ADRs |
|-----|-------|--------|--------------|------|
| [SDD-001](SDD-001-domain-and-application.md) | Domain and Application | Approved for Task Decomposition | FR-001, FR-002, FR-003, FR-004, FR-005, DATA-001, DATA-002, NFR-007, NFR-002 | ADR-001, ADR-002, ADR-004, ADR-006, ADR-007 |
| [SDD-002](SDD-002-persistence-and-infrastructure.md) | Persistence and Infrastructure | Approved for Task Decomposition | DATA-001, DATA-002, DEL-002, NFR-004 | ADR-003, ADR-004, ADR-007 |
| [SDD-003](SDD-003-worker-and-external-integration.md) | Worker and External Integration | Approved for Task Decomposition | FR-005, INT-001, INT-002, DATA-002, OPT-001 | ADR-004, ADR-005, ADR-007 |
| [SDD-004](SDD-004-api-http.md) | API HTTP | Approved for Task Decomposition | FR-001, FR-002, FR-003, FR-004, UI-002, UI-005, UI-006, NFR-006, INT-003, OPT-003 | ADR-006, ADR-007, ADR-010 |
| [SDD-005](SDD-005-frontend-angular.md) | Frontend Angular | Approved for Task Decomposition | UI-001, UI-002, UI-003, UI-004, UI-005, UI-006, NFR-005, INT-003 | ADR-007, ADR-008 |
| [SDD-006](SDD-006-testing-and-harness-strategy.md) | Testing and Harness Strategy | Approved for Task Decomposition | OPT-002, NFR-001, NFR-005 | ADR-009 |
| [SDD-007](SDD-007-observability-and-error-handling.md) | Observability and Error Handling | Approved for Task Decomposition | OPT-001, NFR-001, NFR-003 | ADR-010 |

## Dependency Order

A ordem abaixo reflete dependências reais entre especificações (não entre TASKs, que serão decompostas em etapa futura):

1. **SDD-001 — Domain and Application** — base de todo o sistema; define a entidade `Holiday`, `IHolidayRepository`, `IExternalHolidayApiClient` e os serviços de aplicação consumidos por todas as demais especificações.
2. **SDD-002 — Persistence and Infrastructure** — implementa `IHolidayRepository` definido em SDD-001; necessário antes de qualquer especificação que dependa de dados realmente persistidos.
3. **SDD-003 — Worker and External Integration** — implementa `IExternalHolidayApiClient` e consome `IHolidaySynchronizationService` (SDD-001) sobre a persistência real (SDD-002).
4. **SDD-004 — API HTTP** — expõe `IHolidayService` (SDD-001) via HTTP, sobre a persistência real (SDD-002); pode ser especificada/decomposta em paralelo a SDD-003, mas ambas dependem de SDD-001/SDD-002.
5. **SDD-007 — Observability and Error Handling** — detalha o formato de erro e o health check já referenciados por SDD-004; naturalmente sequenciado logo após a API existir, mas conceitualmente poderia ser feito em paralelo a SDD-004.
6. **SDD-005 — Frontend Angular** — consome os contratos definidos em SDD-004; depende de a API estar especificada (e, para execução real, implementada).
7. **SDD-006 — Testing and Harness Strategy** — consolida os Harness Checks definidos em todas as especificações anteriores; sua execução real (o Harness em si) só é possível após SDD-001 a SDD-005/SDD-007 estarem implementados.

Esta ordem deverá orientar a futura criação das TASKs (etapa não realizada aqui).
