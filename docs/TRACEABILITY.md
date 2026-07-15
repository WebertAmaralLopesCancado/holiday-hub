# HolidayHub Requirements Traceability Matrix

## Status Legend

- NOT SPECIFIED
- SPECIFIED
- TASKED
- IMPLEMENTED
- TESTED
- HARNESS VERIFIED

## Requirements Matrix

| Requirement ID | Summary | ADR | SDD | Task | Automated Test | Harness Check | Status |
|-----------------|---------|-----|-----|------|-----------------|-----------------|--------|
| FR-001 | CRUD completo para a entidade de Feriados | ADR-001, ADR-002, ADR-004, ADR-006 | SDD-001, SDD-004 | TASK-002, TASK-004, TASK-017 | TBD | HC-008, HC-009, HC-010, HC-011 | TASKED |
| FR-002 | Endpoint de consulta dos registros | ADR-001, ADR-006 | SDD-001, SDD-004 | TASK-005, TASK-018, TASK-019 | TBD | HC-009, HC-014 | TASKED |
| FR-003 | Endpoint de edição dos registros | ADR-001, ADR-004, ADR-006 | SDD-001, SDD-004 | TASK-006, TASK-020 | TBD | HC-010, HC-001 | TASKED |
| FR-004 | Endpoint de exclusão dos registros | ADR-001, ADR-006 | SDD-001, SDD-004 | TASK-007, TASK-021 | TBD | HC-011 | TASKED |
| FR-005 | Worker/Background Service/Microserviço de consumo periódico da API externa | ADR-001, ADR-004, ADR-005 | SDD-001, SDD-003 | TASK-008, TASK-013, TASK-015 | TBD | HC-004, HC-005 | TASKED |
| INT-001 | Consumo da API pública externa de feriados nacionais | ADR-005 | SDD-003 | TASK-012, TASK-014 | TBD | HC-004 | TASKED |
| INT-002 | Execução periódica da consulta à API externa | ADR-005 | SDD-003 | TASK-015 | TBD | HC-004, HC-005 | TASKED |
| INT-003 | Frontend consome a API do backend | ADR-001 | SDD-004, SDD-005 | TASK-027 | TBD | HC-015 | TASKED |
| DATA-001 | Tabela com os mesmos atributos retornados pela API externa | ADR-002, ADR-003, ADR-004, ADR-007 | SDD-001, SDD-002 | TASK-002, TASK-009 | TBD | HC-002, HC-003 | TASKED |
| DATA-002 | Persistência automática dos dados sincronizados | ADR-003, ADR-004, ADR-005 | SDD-001, SDD-002, SDD-003 | TASK-008, TASK-010, TASK-011, TASK-015 | TBD | HC-002, HC-004, HC-005 | TASKED |
| UI-001 | Aplicação frontend consumindo a API do backend | ADR-008 | SDD-005 | TASK-026 | TBD | HC-015 | TASKED |
| UI-002 | Grid com paginação de 5 registros por página | ADR-006, ADR-007, ADR-008 | SDD-004, SDD-005 | TASK-019, TASK-028 | TBD | HC-014 | TASKED |
| UI-003 | Edição de registros via botão/ícone | ADR-008 | SDD-004, SDD-005 | TASK-020, TASK-031 | TBD | HC-010 | TASKED |
| UI-004 | Exclusão de registros via botão/ícone | ADR-008 | SDD-004, SDD-005 | TASK-021, TASK-032 | TBD | HC-011 | TASKED |
| UI-005 | Filtro de pesquisa por Nome | ADR-006, ADR-008 | SDD-004, SDD-005 | TASK-019, TASK-029 | TBD | HC-012 | TASKED |
| UI-006 | Filtro de pesquisa por Data | ADR-006, ADR-007, ADR-008 | SDD-004, SDD-005 | TASK-019, TASK-029 | TBD | HC-013 | TASKED |
| NFR-001 | Qualidade e legibilidade do código | ADR-009, ADR-010 | SDD-006, SDD-007 | TASK-033 | TBD | HC-018 | TASKED |
| NFR-002 | Organização adequada da solução | ADR-001 | SDD-001 | TASK-001 | TBD | HC-017 | TASKED |
| NFR-003 | Boas práticas de arquitetura de software | ADR-001, ADR-010 | SDD-007 | TASK-023, TASK-024 | TBD | — | TASKED |
| NFR-004 | Modelagem adequada do banco de dados | ADR-003 | SDD-002 | TASK-009, TASK-010 | TBD | HC-003 | TASKED |
| NFR-005 | Funcionamento correto da aplicação ponta a ponta | ADR-008, ADR-009 | SDD-005, SDD-006 | TASK-030, TASK-033 | TBD | HC-015, HC-016 | TASKED |
| NFR-006 | Backend expõe dados em formato estruturado consumível pelo frontend | ADR-006 | SDD-004 | TASK-016, TASK-019 | TBD | HC-007 | TASKED |
| NFR-007 | Consistência entre dados sincronizados e endpoints de consulta | ADR-004 | SDD-001 | TASK-008, TASK-010 | TBD | HC-001 | TASKED |
| OPT-001 | Boas práticas de desenvolvimento (DI, separação de responsabilidades, tratamento de erros, logs) | ADR-005, ADR-010 | SDD-003, SDD-007 | TASK-014, TASK-025 | TBD | — | TASKED |
| OPT-002 | Testes unitários para os principais métodos | ADR-009 | SDD-006 | TASK-002–TASK-032 (cumulativo), TASK-033 | TBD | HC-018 | TASKED |
| OPT-003 | Documentação da API (Swagger/OpenAPI) | — | SDD-004 | TASK-022 | TBD | — | TASKED |
| DEL-001 | Código-fonte completo | — | TBD | — | TBD | TBD | NOT SPECIFIED |
| DEL-002 | Script de criação do banco de dados ou migrations | ADR-003 | SDD-002 | TASK-009 | TBD | — | TASKED |
| DEL-003 | Link para o repositório | — | TBD | — | TBD | TBD | NOT SPECIFIED |
| DEL-004 | Instruções básicas de execução (README) | — | — | TASK-034 | TBD | TBD | TASKED |

> DEL-001 e DEL-003 permanecem `NOT SPECIFIED`, sem TASK: o primeiro é satisfeito pela soma de todas as demais TASKs (não é uma implementação própria), o segundo é uma ação manual de entrega (compartilhar um link), não uma TASK de implementação.
> DEL-004 avança diretamente de `NOT SPECIFIED` para `TASKED` (TASK-034), sem SDD intermediário — decisão consistente com `docs/sdd/README.md`, que já registrava que requisitos de logística de entrega não exigem Software Design Document; a TASK em si é suficiente para orientar a redação do README.
> Coluna "Automated Test" permanece `TBD` — será preenchida somente quando os testes de cada TASK forem efetivamente implementados (fora do escopo desta etapa de decomposição).
