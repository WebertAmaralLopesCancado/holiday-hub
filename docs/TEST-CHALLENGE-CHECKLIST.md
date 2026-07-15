# HolidayHub Technical Challenge Checklist

## Backend

- [ ] FR-001 — Implementar um CRUD completo para a entidade de Feriados (SDD-001, SDD-004)
- [ ] FR-002 — Disponibilizar endpoint(s) de consulta dos registros (SDD-001, SDD-004)
- [ ] FR-003 — Disponibilizar endpoint(s) de edição dos registros (SDD-001, SDD-004)
- [ ] FR-004 — Disponibilizar endpoint(s) de exclusão dos registros (SDD-001, SDD-004)
- [ ] NFR-006 — Backend expõe dados em formato estruturado (ex.: JSON via HTTP) consumível pelo frontend (SDD-004)

## Worker and Integration

- [ ] FR-005 — Criar Worker Service, Background Service ou Microserviço para consumo periódico da API de feriados nacionais (SDD-001, SDD-003)
- [ ] INT-001 — Consumir a API pública `http://dadosbr.github.io/feriados/nacionais.json` (SDD-003)
- [ ] INT-002 — Execução periódica da consulta à API externa (SDD-003)
- [ ] NFR-007 — Consistência entre dados sincronizados pelo Worker e endpoints de consulta (SDD-001)

## Database

- [ ] DATA-001 — Criar tabela contendo os mesmos atributos retornados pela API externa (SDD-001, SDD-002)
- [ ] DATA-002 — Persistir automaticamente os dados retornados pela API nessa tabela (SDD-001, SDD-002, SDD-003)
- [ ] NFR-004 — Modelagem adequada do banco de dados (SDD-002)

## Frontend

- [ ] UI-001 — Desenvolver aplicação frontend consumindo a API do backend (SDD-005)
- [ ] INT-003 — Frontend consome a API desenvolvida na etapa de backend (SDD-004, SDD-005)
- [ ] UI-002 — Exibir registros em grid com paginação de 5 registros por página (SDD-004, SDD-005)
- [ ] UI-003 — Permitir edição dos registros via botão/ícone de edição (SDD-004, SDD-005)
- [ ] UI-004 — Permitir exclusão dos registros via botão/ícone de remoção (SDD-004, SDD-005)
- [ ] UI-005 — Filtro de pesquisa por Nome (SDD-004, SDD-005)
- [ ] UI-006 — Filtro de pesquisa por Data (SDD-004, SDD-005)

## Optional Differentials

- [ ] OPT-001 — Boas práticas de desenvolvimento (injeção de dependência, separação de responsabilidades, tratamento de erros, logs, etc.) (SDD-003, SDD-007)
- [ ] OPT-002 — Criar testes unitários para os principais métodos (SDD-006)
- [ ] OPT-003 — Utilizar documentação da API (Swagger/OpenAPI) (SDD-004)

## Delivery

- [ ] DEL-001 — Código-fonte completo
- [ ] DEL-002 — Script de criação do banco de dados ou migrations (SDD-002)
- [ ] DEL-003 — Link para o repositório (GitHub, GitLab ou Azure DevOps)
- [ ] DEL-004 — Instruções básicas para execução da aplicação (README)

## Evaluation Readiness

- [ ] EVAL-001 — Organização da solução (SDD-001)
- [ ] EVAL-002 — Qualidade e legibilidade do código (SDD-006)
- [ ] EVAL-003 — Boas práticas de desenvolvimento (SDD-003, SDD-007)
- [ ] EVAL-004 — Arquitetura da aplicação (SDD-001)
- [ ] EVAL-005 — Modelagem do banco de dados (SDD-002)
- [ ] EVAL-006 — Funcionamento da aplicação (SDD-005, SDD-006)
- [ ] NFR-001 — Qualidade e legibilidade do código (SDD-006, SDD-007)
- [ ] NFR-002 — Organização adequada da solução (SDD-001)
- [ ] NFR-003 — Boas práticas de arquitetura de software (SDD-007)
- [ ] NFR-005 — Funcionamento correto da aplicação ponta a ponta (SDD-005, SDD-006)
