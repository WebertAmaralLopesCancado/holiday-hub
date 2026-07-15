# SDD-006 — Testing and Harness Strategy

## Status

Approved for Task Decomposition

## Purpose

Especificar a estratégia de testes por camada (isolamento, uso de SQLite real, `WebApplicationFactory`) e consolidar o catálogo mestre de Harness Checks (`HC-001` a `HC-019`) que provam, de forma executável, que o sistema montado funciona ponta a ponta.

## Requirements

OPT-002, NFR-001, NFR-005

## Architecture Decisions

ADR-009 (Testing and Harness Strategy)

## Scope

- Estratégia de testes por camada de produção (Domain, Application, Infrastructure, API, Frontend).
- Estratégia de isolamento entre testes que tocam banco de dados.
- Catálogo mestre e consolidado de Harness Checks (`HC-001` a `HC-019`), com origem e ordem de execução.
- Diferença operacional entre "suíte de testes automatizados" e "Harness".

## Out of Scope

- Escrita dos testes em si (implementação, TASKs futuras).
- Implementação do Harness em si (script/execução, TASKs futuras).
- Regras de negócio específicas de cada camada (já definidas em SDD-001 a SDD-005/SDD-007; este documento apenas define **como** essas regras são verificadas, não **quais** são).

## Design

### Estratégia de testes por camada

- **Domain**: testes puros, sem test doubles (Domain não tem dependências externas — ADR-002).
- **Application**: testes com test doubles (fakes/mocks) para `IHolidayRepository` e `IExternalHolidayApiClient` — sem banco de dados real, sem HTTP real.
- **Infrastructure**: testes de integração contra **SQLite real** — nunca o provider EF Core InMemory (ADR-003/ADR-009), para validar migrations, mapeamentos e a constraint de unicidade real.
- **API**: testes de integração via `WebApplicationFactory<Program>`, exercitando o pipeline HTTP completo contra uma instância de teste isolada do banco.
- **Frontend**: testes de componente/serviço usando o framework de teste padrão do Angular CLI vigente, com `HttpClient` mockado (sem chamada de rede real).

### Isolamento entre testes

Toda classe de teste que toca o banco de dados (Infrastructure, API) usa uma **instância de banco de dados isolada e exclusiva daquela classe** (ex.: um arquivo/conexão SQLite com nome único por classe de teste, criado via migrations no setup e descartado no teardown). Isso garante que testes possam rodar em paralelo sem uma classe observar dados escritos por outra.

### Harness — papel e distinção de testes automatizados

O Harness (ADR-009) executa contra o **sistema real e montado** (processos buildados e em execução), não contra um host de teste em processo. Ele prova que builds, execução, sincronização, persistência, CRUD, filtros e paginação funcionam de ponta a ponta a partir de uma perspectiva externa — complementando, não substituindo, a suíte de testes automatizados.

### Catálogo mestre de Harness Checks

| HC | Origin | Proves |
|----|--------|--------|
| HC-001 | SDD-001 | Edição manual sobrevive a um ciclo de sincronização subsequente. |
| HC-002 | SDD-002 | Dados persistem entre reinícios do processo da API. |
| HC-003 | SDD-002 | Constraint de unicidade da chave natural é respeitada após múltiplas sincronizações. |
| HC-004 | SDD-003 | Worker popula o banco a partir da API externa real no startup, para o `syncYear` corrente. |
| HC-005 | SDD-003 | Executar o ciclo de sincronização duas vezes com o mesmo `syncYear` é idempotente (sem duplicatas). |
| HC-006 | SDD-003 | Feriado não resolvível (ano ausente, `variableDates` vazio ou data em formato inválido) é ignorado sem derrubar o processo, com log de aviso. |
| HC-007 | SDD-004 | API inicia e responde a uma requisição HTTP real. |
| HC-008 | SDD-004 | `POST /api/holidays` cria um registro recuperável. |
| HC-009 | SDD-004 | `GET /api/holidays/{id}` retorna um registro existente. |
| HC-010 | SDD-004 | `PUT /api/holidays/{id}` atualiza um registro e marca `isManuallyModified`. |
| HC-011 | SDD-004 | `DELETE /api/holidays/{id}` remove um registro (404 subsequente). |
| HC-012 | SDD-004 | Filtro por nome retorna apenas correspondências. |
| HC-013 | SDD-004 | Filtro por data retorna apenas correspondências. |
| HC-014 | SDD-004 | Paginação retorna exatamente 5 itens por página (UI-002). |
| HC-015 | SDD-005 | Build do frontend é concluído com sucesso. |
| HC-016 | SDD-005 | Suíte de testes do frontend (quando existente) passa. |
| HC-017 | SDD-006 | `dotnet build` da solução completa é concluído sem erros. |
| HC-018 | SDD-006 | Suíte de testes automatizados do backend (Domain/Application/Infrastructure/API) passa integralmente. |
| HC-019 | SDD-007 | Health check reporta status saudável com dependências disponíveis. |

### Ordem de execução recomendada do Harness

1. HC-017 (build da solução) e HC-015 (build do frontend).
2. HC-018 (suíte de testes do backend) e HC-016 (suíte de testes do frontend).
3. HC-007 (API responde) e HC-019 (health check).
4. HC-004, HC-005, HC-006 (Worker/sincronização).
5. HC-002, HC-003 (persistência).
6. HC-008, HC-009, HC-010, HC-011 (CRUD via HTTP).
7. HC-012, HC-013, HC-014 (filtros e paginação).
8. HC-001 (precedência de edição manual — depende de HC-010 e de um ciclo de sincronização subsequente).

## Components

- Convenção de projetos de teste por camada (`HolidayHub.Domain.Tests`, `HolidayHub.Application.Tests`, `HolidayHub.Infrastructure.Tests`, `HolidayHub.Api.Tests`, testes do frontend Angular).
- Mecanismo de isolamento de banco de dados por classe de teste (Infrastructure/API).
- Script/execução do Harness (implementação futura, fora de escopo aqui).

## Data and Contracts

Não aplicável — este SDD é estrutural/processual, não introduz entidades ou contratos de dados novos.

## Business Rules

- **BR-001**: Testes de Domain nunca usam test doubles (não há dependências a substituir).
- **BR-002**: Testes de Infrastructure e API nunca usam o provider EF Core InMemory — sempre SQLite real.
- **BR-003**: Cada classe de teste que toca o banco de dados usa uma instância de banco isolada e exclusiva.
- **BR-004**: O Harness executa contra o sistema real, buildado e em execução — nunca contra um host de teste em processo.
- **BR-005**: O Harness é executado após a suíte de testes automatizados passar integralmente, e não a substitui.

## Error Scenarios

| Scenario | Expected Behavior |
|----------|--------------------|
| Um teste de Infrastructure/API falha por dado residual de outra classe de teste | Indica falha de isolamento — a classe deve ser corrigida para usar uma instância de banco exclusiva (BR-003), não um ajuste de asserção. |
| `dotnet build` falha | Harness reporta HC-017 como falho e interrompe a execução dos checks subsequentes que dependem de um binário buildado. |
| Suíte de testes automatizados falha | Harness reporta HC-018 como falho; checks de sistema em execução (HC-004 em diante) ainda podem ser executados independentemente, mas o relatório deve destacar a falha de testes separadamente. |

## Acceptance Criteria

- **AC-001**: Dada a solução completa, quando `dotnet build` é executado, então conclui sem erros (HC-017).
- **AC-002**: Dada a suíte de testes do backend, quando executada, então todos os testes passam, e nenhum teste de Infrastructure/API depende do provider EF Core InMemory (HC-018).
- **AC-003**: Dadas duas classes de teste que tocam o banco de dados executando na mesma sessão, quando ambas rodam, então nenhuma observa dados escritos pela outra.
- **AC-004**: Dado que o Harness executa seu checklist completo, quando a execução termina, então um relatório identifica cada `HC` como aprovado ou reprovado, com evidência observável associada (resposta HTTP capturada, trecho de log, contagem de registros).

## TDD Expectations

Esta especificação é, em si, a definição do processo de TDD por camada — os testes previstos em SDD-001 (Domain/Application), SDD-002 (Infrastructure), SDD-003 (Worker), SDD-004 (API) e SDD-005 (Frontend) deverão ser escritos antes da implementação de cada comportamento correspondente, seguindo o isolamento e os test doubles definidos aqui. Nenhum teste adicional além dos já listados nesses SDDs é definido por este documento — ele apenas normaliza **como** eles são escritos/isolados.

## Harness Evidence

- **HC-017**: Provar que `dotnet build` da solução completa é concluído sem erros.
- **HC-018**: Provar que a suíte de testes automatizados do backend passa integralmente.

## Dependencies

- Depende de: SDD-001, SDD-002, SDD-003, SDD-004, SDD-005, SDD-007 (consolida os Harness Checks definidos em cada um).
- É pré-requisito conceitual para a futura implementação do script/execução do Harness (fora de escopo desta etapa).
