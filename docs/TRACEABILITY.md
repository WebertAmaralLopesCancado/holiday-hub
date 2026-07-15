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
| FR-001 | CRUD completo para a entidade de Feriados | ADR-001, ADR-002, ADR-004, ADR-006 | SDD-001, SDD-004 | TBD | TBD | HC-008, HC-009, HC-010, HC-011 | SPECIFIED |
| FR-002 | Endpoint de consulta dos registros | ADR-001, ADR-006 | SDD-001, SDD-004 | TBD | TBD | HC-009, HC-014 | SPECIFIED |
| FR-003 | Endpoint de edição dos registros | ADR-001, ADR-004, ADR-006 | SDD-001, SDD-004 | TBD | TBD | HC-010, HC-001 | SPECIFIED |
| FR-004 | Endpoint de exclusão dos registros | ADR-001, ADR-006 | SDD-001, SDD-004 | TBD | TBD | HC-011 | SPECIFIED |
| FR-005 | Worker/Background Service/Microserviço de consumo periódico da API externa | ADR-001, ADR-004, ADR-005 | SDD-001, SDD-003 | TBD | TBD | HC-004, HC-005 | SPECIFIED |
| INT-001 | Consumo da API pública externa de feriados nacionais | ADR-005 | SDD-003 | TBD | TBD | HC-004 | SPECIFIED |
| INT-002 | Execução periódica da consulta à API externa | ADR-005 | SDD-003 | TBD | TBD | HC-004, HC-005 | SPECIFIED |
| INT-003 | Frontend consome a API do backend | ADR-001 | SDD-004, SDD-005 | TBD | TBD | HC-015 | SPECIFIED |
| DATA-001 | Tabela com os mesmos atributos retornados pela API externa | ADR-002, ADR-003, ADR-004, ADR-007 | SDD-001, SDD-002 | TBD | TBD | HC-002, HC-003 | SPECIFIED |
| DATA-002 | Persistência automática dos dados sincronizados | ADR-003, ADR-004, ADR-005 | SDD-001, SDD-002, SDD-003 | TBD | TBD | HC-002, HC-004, HC-005 | SPECIFIED |
| UI-001 | Aplicação frontend consumindo a API do backend | ADR-008 | SDD-005 | TBD | TBD | HC-015 | SPECIFIED |
| UI-002 | Grid com paginação de 5 registros por página | ADR-006, ADR-007, ADR-008 | SDD-004, SDD-005 | TBD | TBD | HC-014 | SPECIFIED |
| UI-003 | Edição de registros via botão/ícone | ADR-008 | SDD-004, SDD-005 | TBD | TBD | HC-010 | SPECIFIED |
| UI-004 | Exclusão de registros via botão/ícone | ADR-008 | SDD-004, SDD-005 | TBD | TBD | HC-011 | SPECIFIED |
| UI-005 | Filtro de pesquisa por Nome | ADR-006, ADR-008 | SDD-004, SDD-005 | TBD | TBD | HC-012 | SPECIFIED |
| UI-006 | Filtro de pesquisa por Data | ADR-006, ADR-007, ADR-008 | SDD-004, SDD-005 | TBD | TBD | HC-013 | SPECIFIED |
| NFR-001 | Qualidade e legibilidade do código | ADR-009, ADR-010 | SDD-006, SDD-007 | TBD | TBD | HC-018 | SPECIFIED |
| NFR-002 | Organização adequada da solução | ADR-001 | SDD-001 | TBD | TBD | HC-017 | SPECIFIED |
| NFR-003 | Boas práticas de arquitetura de software | ADR-001, ADR-010 | SDD-007 | TBD | TBD | — | SPECIFIED |
| NFR-004 | Modelagem adequada do banco de dados | ADR-003 | SDD-002 | TBD | TBD | HC-003 | SPECIFIED |
| NFR-005 | Funcionamento correto da aplicação ponta a ponta | ADR-008, ADR-009 | SDD-005, SDD-006 | TBD | TBD | HC-015, HC-016 | SPECIFIED |
| NFR-006 | Backend expõe dados em formato estruturado consumível pelo frontend | ADR-006 | SDD-004 | TBD | TBD | HC-007 | SPECIFIED |
| NFR-007 | Consistência entre dados sincronizados e endpoints de consulta | ADR-004 | SDD-001 | TBD | TBD | HC-001 | SPECIFIED |
| OPT-001 | Boas práticas de desenvolvimento (DI, separação de responsabilidades, tratamento de erros, logs) | ADR-005, ADR-010 | SDD-003, SDD-007 | TBD | TBD | — | SPECIFIED |
| OPT-002 | Testes unitários para os principais métodos | ADR-009 | SDD-006 | TBD | TBD | HC-018 | SPECIFIED |
| OPT-003 | Documentação da API (Swagger/OpenAPI) | — | SDD-004 | TBD | TBD | — | SPECIFIED |
| DEL-001 | Código-fonte completo | — | TBD | TBD | TBD | TBD | NOT SPECIFIED |
| DEL-002 | Script de criação do banco de dados ou migrations | ADR-003 | SDD-002 | TBD | TBD | — | SPECIFIED |
| DEL-003 | Link para o repositório | — | TBD | TBD | TBD | TBD | NOT SPECIFIED |
| DEL-004 | Instruções básicas de execução (README) | — | TBD | TBD | TBD | TBD | NOT SPECIFIED |

> DEL-001, DEL-003 e DEL-004 permanecem `NOT SPECIFIED` deliberadamente: são itens de logística de entrega (código-fonte, link de repositório, README) que não descrevem um comportamento de sistema a ser projetado — não há "o quê construir" para um SDD especificar além do próprio ato de entrega.
