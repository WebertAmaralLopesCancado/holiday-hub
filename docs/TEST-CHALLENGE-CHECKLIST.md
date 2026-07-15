# HolidayHub Technical Challenge Checklist

## Backend

- [ ] FR-001 — Implementar um CRUD completo para a entidade de Feriados (SDD-001, SDD-004; TASK-002, TASK-004, TASK-017)
- [ ] FR-002 — Disponibilizar endpoint(s) de consulta dos registros (SDD-001, SDD-004; TASK-005, TASK-018, TASK-019)
- [ ] FR-003 — Disponibilizar endpoint(s) de edição dos registros (SDD-001, SDD-004; TASK-006, TASK-020)
- [ ] FR-004 — Disponibilizar endpoint(s) de exclusão dos registros (SDD-001, SDD-004; TASK-007, TASK-021)
- [ ] NFR-006 — Backend expõe dados em formato estruturado (ex.: JSON via HTTP) consumível pelo frontend (SDD-004; TASK-016, TASK-019)

## Worker and Integration

- [ ] FR-005 — Criar Worker Service, Background Service ou Microserviço para consumo periódico da API de feriados nacionais (SDD-001, SDD-003; TASK-008, TASK-013, TASK-015)
- [ ] INT-001 — Consumir a API pública `http://dadosbr.github.io/feriados/nacionais.json` (SDD-003; TASK-012, TASK-014)
- [ ] INT-002 — Execução periódica da consulta à API externa (SDD-003; TASK-015)
- [ ] NFR-007 — Consistência entre dados sincronizados pelo Worker e endpoints de consulta (SDD-001; TASK-008, TASK-010)

## Database

- [ ] DATA-001 — Criar tabela contendo os mesmos atributos retornados pela API externa (SDD-001, SDD-002; TASK-002, TASK-009)
- [ ] DATA-002 — Persistir automaticamente os dados retornados pela API nessa tabela (SDD-001, SDD-002, SDD-003; TASK-008, TASK-010, TASK-011, TASK-015)
- [ ] NFR-004 — Modelagem adequada do banco de dados (SDD-002; TASK-009, TASK-010)

## Frontend

- [ ] UI-001 — Desenvolver aplicação frontend consumindo a API do backend (SDD-005; TASK-026)
- [ ] INT-003 — Frontend consome a API desenvolvida na etapa de backend (SDD-004, SDD-005; TASK-027)
- [ ] UI-002 — Exibir registros em grid com paginação de 5 registros por página (SDD-004, SDD-005; TASK-019, TASK-028)
- [ ] UI-003 — Permitir edição dos registros via botão/ícone de edição (SDD-004, SDD-005; TASK-020, TASK-031)
- [ ] UI-004 — Permitir exclusão dos registros via botão/ícone de remoção (SDD-004, SDD-005; TASK-021, TASK-032)
- [ ] UI-005 — Filtro de pesquisa por Nome (SDD-004, SDD-005; TASK-019, TASK-029)
- [ ] UI-006 — Filtro de pesquisa por Data (SDD-004, SDD-005; TASK-019, TASK-029)

## Optional Differentials

- [ ] OPT-001 — Boas práticas de desenvolvimento (injeção de dependência, separação de responsabilidades, tratamento de erros, logs, etc.) (SDD-003, SDD-007; TASK-014, TASK-025)
- [ ] OPT-002 — Criar testes unitários para os principais métodos (SDD-006; TASK-002–TASK-032 cumulativo, TASK-033)
- [ ] OPT-003 — Utilizar documentação da API (Swagger/OpenAPI) (SDD-004; TASK-022)

## Delivery

- [ ] DEL-001 — Código-fonte completo (sem TASK dedicada — satisfeito pela soma de todas as TASKs)
- [ ] DEL-002 — Script de criação do banco de dados ou migrations (SDD-002; TASK-009)
- [ ] DEL-003 — Link para o repositório (GitHub, GitLab ou Azure DevOps) (sem TASK — ação manual de entrega)
- [ ] DEL-004 — Instruções básicas para execução da aplicação (README) (TASK-034)

## Evaluation Readiness

- [ ] EVAL-001 — Organização da solução (SDD-001; TASK-001)
- [ ] EVAL-002 — Qualidade e legibilidade do código (SDD-006; TASK-033)
- [ ] EVAL-003 — Boas práticas de desenvolvimento (SDD-003, SDD-007; TASK-014, TASK-025)
- [ ] EVAL-004 — Arquitetura da aplicação (SDD-001; TASK-001)
- [ ] EVAL-005 — Modelagem do banco de dados (SDD-002; TASK-009, TASK-010)
- [ ] EVAL-006 — Funcionamento da aplicação (SDD-005, SDD-006; TASK-030, TASK-033)
- [ ] NFR-001 — Qualidade e legibilidade do código (SDD-006, SDD-007; TASK-033)
- [ ] NFR-002 — Organização adequada da solução (SDD-001; TASK-001)
- [ ] NFR-003 — Boas práticas de arquitetura de software (SDD-007; TASK-023, TASK-024)
- [ ] NFR-005 — Funcionamento correto da aplicação ponta a ponta (SDD-005, SDD-006; TASK-030, TASK-033)
