# HolidayHub Technical Challenge Checklist

## Backend

- [ ] FR-001 — Implementar um CRUD completo para a entidade de Feriados
- [ ] FR-002 — Disponibilizar endpoint(s) de consulta dos registros
- [ ] FR-003 — Disponibilizar endpoint(s) de edição dos registros
- [ ] FR-004 — Disponibilizar endpoint(s) de exclusão dos registros
- [ ] NFR-006 — Backend expõe dados em formato estruturado (ex.: JSON via HTTP) consumível pelo frontend

## Worker and Integration

- [ ] FR-005 — Criar Worker Service, Background Service ou Microserviço para consumo periódico da API de feriados nacionais
- [ ] INT-001 — Consumir a API pública `http://dadosbr.github.io/feriados/nacionais.json`
- [ ] INT-002 — Execução periódica da consulta à API externa
- [ ] NFR-007 — Consistência entre dados sincronizados pelo Worker e endpoints de consulta

## Database

- [ ] DATA-001 — Criar tabela contendo os mesmos atributos retornados pela API externa
- [ ] DATA-002 — Persistir automaticamente os dados retornados pela API nessa tabela
- [ ] NFR-004 — Modelagem adequada do banco de dados

## Frontend

- [ ] UI-001 — Desenvolver aplicação frontend consumindo a API do backend
- [ ] INT-003 — Frontend consome a API desenvolvida na etapa de backend
- [ ] UI-002 — Exibir registros em grid com paginação de 5 registros por página
- [ ] UI-003 — Permitir edição dos registros via botão/ícone de edição
- [ ] UI-004 — Permitir exclusão dos registros via botão/ícone de remoção
- [ ] UI-005 — Filtro de pesquisa por Nome
- [ ] UI-006 — Filtro de pesquisa por Data

## Optional Differentials

- [ ] OPT-001 — Boas práticas de desenvolvimento (injeção de dependência, separação de responsabilidades, tratamento de erros, logs, etc.)
- [ ] OPT-002 — Criar testes unitários para os principais métodos
- [ ] OPT-003 — Utilizar documentação da API (Swagger/OpenAPI)

## Delivery

- [ ] DEL-001 — Código-fonte completo
- [ ] DEL-002 — Script de criação do banco de dados ou migrations
- [ ] DEL-003 — Link para o repositório (GitHub, GitLab ou Azure DevOps)
- [ ] DEL-004 — Instruções básicas para execução da aplicação (README)

## Evaluation Readiness

- [ ] EVAL-001 — Organização da solução
- [ ] EVAL-002 — Qualidade e legibilidade do código
- [ ] EVAL-003 — Boas práticas de desenvolvimento
- [ ] EVAL-004 — Arquitetura da aplicação
- [ ] EVAL-005 — Modelagem do banco de dados
- [ ] EVAL-006 — Funcionamento da aplicação
- [ ] NFR-001 — Qualidade e legibilidade do código
- [ ] NFR-002 — Organização adequada da solução
- [ ] NFR-003 — Boas práticas de arquitetura de software
- [ ] NFR-005 — Funcionamento correto da aplicação ponta a ponta
