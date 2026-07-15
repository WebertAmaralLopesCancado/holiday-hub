# HolidayHub Implementation Tasks

## Status Legend

- READY
- BLOCKED
- IN PROGRESS
- DONE
- VERIFIED

## Execution Rule

- Uma TASK por vez é entregue ao Codex.
- Desenvolvimento obrigatório com TDD (RED → GREEN → REFACTOR) sempre que a TASK envolver comportamento testável.
- Codex implementa a TASK entregue.
- Gemini Antigravity realiza validação independente (testes complementares/Harness) após a implementação.
- Uma TASK somente poderá ser considerada VERIFIED após validação aplicável (Gemini e/ou Harness); DONE significa apenas que a implementação e os testes da própria TASK passam.
- TASK-001, TASK-002, TASK-003, TASK-004, TASK-005, TASK-006, TASK-007, TASK-008, TASK-009, TASK-010, TASK-011, TASK-012, TASK-013, TASK-014, TASK-015, TASK-016, TASK-017, TASK-018, TASK-019, TASK-020, TASK-021, TASK-022, TASK-023, TASK-024, TASK-025, TASK-026, TASK-027, TASK-028, TASK-029, TASK-030, TASK-031 e TASK-032 estão VERIFIED; TASK-033 e TASK-034 estão DONE.

## Deferred Wave Verification Mode

- A implementação pode avançar por ondas quando a TASK predecessora estiver DONE.
- O build e a regressão completa devem estar verdes antes do avanço para a próxima onda.
- DONE registra conclusão da implementação e dos testes da TASK, mas não significa validação independente.
- VERIFIED permanece reservado exclusivamente à validação independente do Gemini Antigravity.
- Uma falha futura na validação independente pode exigir correções nas TASKs descendentes impactadas.
- Cada TASK mantém obrigatoriamente seu próprio ciclo TDD e commit isolado.

## Task Index

| Order | Task | Title | SDD | Requirements | Depends On | Initial Status |
|-------|------|-------|-----|--------------|------------|-----------------|
| 1 | TASK-001 | Bootstrap solution and project references | SDD-001 (ADR-001) | NFR-002 | None | VERIFIED |
| 2 | TASK-002 | Domain: Holiday entity and invariants | SDD-001 | FR-001, DATA-001, NFR-002 | TASK-001 | VERIFIED |
| 3 | TASK-003 | Application: ports and query/result DTOs | SDD-001 | FR-001, FR-002, FR-003, FR-004, FR-005, DATA-002, NFR-007 | TASK-001, TASK-002 | VERIFIED |
| 4 | TASK-004 | Application: HolidayService.CreateAsync | SDD-001 | FR-001 | TASK-003 | VERIFIED |
| 5 | TASK-005 | Application: HolidayService GetByIdAsync/GetPagedAsync | SDD-001 | FR-002, UI-002, UI-005, UI-006 | TASK-004 | VERIFIED |
| 6 | TASK-006 | Application: HolidayService.UpdateAsync | SDD-001 | FR-003 | TASK-005 | VERIFIED |
| 7 | TASK-007 | Application: HolidayService.DeleteAsync | SDD-001 | FR-004 | TASK-006 | VERIFIED |
| 8 | TASK-008 | Application: HolidaySynchronizationService.SynchronizeAsync | SDD-001 | FR-005, DATA-002, NFR-007 | TASK-007 | VERIFIED |
| 9 | TASK-009 | Infrastructure: DbContext, EF mapping and initial migration | SDD-002 | DATA-001, NFR-004, DEL-002 | TASK-003 | VERIFIED |
| 10 | TASK-010 | Infrastructure: HolidayRepository implementation | SDD-002 | DATA-001, DATA-002, NFR-004 | TASK-009 | VERIFIED |
| 11 | TASK-011 | Infrastructure: transactional synchronization batch | SDD-002 | DATA-002, NFR-004 | TASK-010 | VERIFIED |
| 12 | TASK-012 | Infrastructure: external holiday API client (raw fetch) | SDD-003 | INT-001 | TASK-001, TASK-003 | VERIFIED |
| 13 | TASK-013 | Infrastructure: external holiday date resolution mapping | SDD-003 | FR-005, INT-001, INT-002, DATA-002 | TASK-012 | VERIFIED |
| 14 | TASK-014 | Infrastructure: external API HTTP resilience | SDD-003 | INT-001, INT-002, OPT-001 | TASK-013 | VERIFIED |
| 15 | TASK-015 | Worker: BackgroundService orchestration | SDD-003 | FR-005, INT-002, DATA-002 | TASK-008, TASK-011, TASK-014 | VERIFIED |
| 16 | TASK-016 | API: bootstrap, DI wiring and startup migration | SDD-004 | NFR-006, DEL-002 | TASK-007, TASK-011 | VERIFIED |
| 17 | TASK-017 | API: POST /api/holidays | SDD-004 | FR-001 | TASK-016 | VERIFIED |
| 18 | TASK-018 | API: GET /api/holidays/{id} | SDD-004 | FR-002 | TASK-017 | VERIFIED |
| 19 | TASK-019 | API: GET /api/holidays (pagination and filters) | SDD-004 | FR-002, UI-002, UI-005, UI-006, NFR-006 | TASK-018 | VERIFIED |
| 20 | TASK-020 | API: PUT /api/holidays/{id} | SDD-004 | FR-003 | TASK-019 | VERIFIED |
| 21 | TASK-021 | API: DELETE /api/holidays/{id} | SDD-004 | FR-004 | TASK-020 | VERIFIED |
| 22 | TASK-022 | API: OpenAPI/Swagger documentation | SDD-004 | OPT-003 | TASK-021 | VERIFIED |
| 23 | TASK-023 | Observability: global exception handling and Problem Details | SDD-007 | OPT-001, NFR-003 | TASK-021 | VERIFIED |
| 24 | TASK-024 | Observability: health check endpoint | SDD-007 | NFR-003 | TASK-023 | VERIFIED |
| 25 | TASK-025 | Observability: Worker structured logging scenarios | SDD-007 | OPT-001 | TASK-015, TASK-014 | VERIFIED |
| 26 | TASK-026 | Frontend: Angular workspace bootstrap | SDD-005 | UI-001 | TASK-001 | VERIFIED |
| 27 | TASK-027 | Frontend: HolidayApiService | SDD-005 | UI-001, INT-003 | TASK-026, TASK-024 | VERIFIED |
| 28 | TASK-028 | Frontend: Holiday grid and pagination | SDD-005 | UI-002 | TASK-027, TASK-019 | VERIFIED |
| 29 | TASK-029 | Frontend: name and date filters | SDD-005 | UI-005, UI-006 | TASK-028 | VERIFIED |
| 30 | TASK-030 | Frontend: loading, empty and error states | SDD-005 | NFR-005 | TASK-028 | VERIFIED |
| 31 | TASK-031 | Frontend: edit dialog | SDD-005 | UI-003 | TASK-027, TASK-020 | VERIFIED |
| 32 | TASK-032 | Frontend: delete confirmation flow | SDD-005 | UI-004 | TASK-028, TASK-021 | VERIFIED |
| 33 | TASK-033 | Harness: consolidated execution of HC-001 to HC-019 | SDD-006 | OPT-002, NFR-001, NFR-005 | TASK-022, TASK-025, TASK-029, TASK-030, TASK-031, TASK-032 | DONE |
| 34 | TASK-034 | Documentation: final README | — (DEL-004, delivery logistics) | DEL-004 | TASK-033 | DONE |

## Notes

- A ordem reflete a direção de dependência definida em ADR-001 (Domain → Application → Infrastructure → Worker/API → Frontend) e a distinção entre falha de payload e falha de resolução de registro individual definida em ADR-005 (revisado).
- TASK-034 (README) implementa diretamente DEL-004 sem uma SDD associada, consistente com a decisão registrada em `docs/sdd/README.md`/`docs/TRACEABILITY.md` de que requisitos de logística de entrega (DEL-001, DEL-003, DEL-004) não exigem Software Design Document.
- DEL-001 (código-fonte completo) e DEL-003 (link do repositório) não possuem TASK dedicada: o primeiro é satisfeito pela soma de todas as demais TASKs, o segundo é uma ação manual do responsável pela entrega, não uma implementação.
- **Correção de limite de escopo (auditoria):** TASK-001 é exclusivamente o bootstrap da solução .NET (nenhum artefato Angular/npm/TypeScript); TASK-026 é a única responsável por criar e configurar o workspace Angular (`ng new`, `package.json`, `angular.json`). A versão anterior de TASK-001 mencionava indevidamente a criação do workspace Angular e um cenário de build de frontend (TS-003); isso foi removido, e o Harness Impact correspondente (HC-015, HC-016) permanece exclusivamente associado a TASK-026.
