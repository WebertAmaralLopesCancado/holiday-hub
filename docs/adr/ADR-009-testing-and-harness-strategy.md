# ADR-009 — Testing and Harness Strategy

## Status

Accepted

## Date

2026-07-15

## Context

O desenvolvimento seguirá TDD (guiado pelo Codex na etapa de implementação), e testes unitários são um diferencial explícito (OPT-002). É necessário definir a estratégia arquitetural de testes por camada (Domain, Application, Infrastructure, API, frontend) e o papel conceitual do Harness (verificação executável ponta a ponta, responsabilidade do Gemini Antigravity), diferenciando-o claramente de testes automatizados de unidade/integração.

## Decision

- **Domain unit tests:** testam a entidade `Holiday` isoladamente, sem mocks (Domain não tem dependências externas).
- **Application unit tests:** testam os serviços de aplicação usando fakes/mocks das portas `IHolidayRepository` e `IExternalHolidayApiClient` (definidas em Application) — sem banco de dados real, sem HTTP real.
- **Infrastructure integration tests:** usam **SQLite real** (conexão `Data Source=:memory:` mantida aberta durante o teste, ou arquivo temporário) para validar o repositório, mapeamentos e a constraint de unicidade da chave natural (ADR-004) contra um motor relacional real. **O provider EF Core InMemory não é usado**, mesmo em testes (ver ADR-003) — para evitar mascarar diferenças de comportamento entre o provider InMemory e um banco relacional real (ex.: constraints não aplicadas).
- **API integration tests:** usam `WebApplicationFactory<Program>` para exercitar o pipeline HTTP completo (roteamento, model binding, status codes, paginação/filtros) contra uma instância de teste isolada do banco SQLite.
- **Frontend unit tests:** cobrem componentes e serviços-chave (ex.: `HolidayApiService`, componente de grid/filtro) usando o framework de teste padrão do Angular CLI vigente no momento da implementação.
- **Harness end-to-end:** o Harness é uma **verificação executável e de caixa-preta do sistema já montado** (build + run + chamar + observar), distinta em propósito dos testes acima:
  - Testes de unidade/integração validam **código em isolamento** (ou contra um host de teste em processo) e podem passar mesmo que o artefato final esteja mal configurado (ex.: connection string errada, migration não aplicada, porta incorreta, CORS bloqueando o frontend).
  - O Harness valida que o **sistema realmente builda e roda como um todo**, a partir de uma perspectiva externa, sem conhecimento do código interno.
  - Checks conceituais que o Harness deverá cobrir (implementação em etapa futura, não nesta): build da solução .NET (`dotnet build`) e do frontend (`ng build`); a API sobe e responde a uma chamada HTTP real; o Worker executa uma sincronização real e popula o banco de dados a partir da API externa (ou de um fake controlado, a decidir em SDD); os dados persistem entre reinícios do processo da API; um fluxo real de CRUD via HTTP (criar, ler, atualizar, excluir) é executado e observado; filtros por nome/data e paginação são exercitados via chamadas HTTP reais com parâmetros; o build (e, se existentes, os testes) do frontend são executados.
  - O Harness corresponde à coluna "Harness Check" e ao status "HARNESS VERIFIED" da matriz de rastreabilidade (`docs/TRACEABILITY.md`) — o nível mais alto de verificação, acima de "TESTED".

## Rationale

A escolha de SQLite real (em vez do provider InMemory) para testes de Infrastructure e API é uma decisão direta de fidelidade: o objetivo desses testes é provar que o mapeamento, as migrations e as constraints (como a unicidade da chave natural de ADR-004) funcionam de fato contra um banco relacional — algo que o provider InMemory não garante, pois não aplica constraints reais. Isso mantém a pirâmide de testes coerente: testes de unidade rápidos e isolados (Domain/Application) na base, testes de integração mais lentos mas fiéis (Infrastructure/API) no meio, e o Harness (mais lento, mais realista) no topo.

`WebApplicationFactory` foi escolhido por ser o mecanismo padrão do ASP.NET Core para testes de integração de API sem precisar hospedar um processo HTTP real separado, mantendo os testes de integração rápidos o suficiente para rodar em CI/local frequentemente.

## Alternatives Considered

### Alternative: EF Core InMemory provider para testes de Infrastructure/API

Reason rejected: já rejeitado como motor de persistência em ADR-003 pelos mesmos motivos de fidelidade — não aplica constraints reais (ex.: índice único da chave natural), podendo esconder bugs de deduplicação que só se manifestariam contra SQLite real.

### Alternative: Mockar completamente o `DbContext` em testes de Infrastructure

Reason rejected: um `DbContext` mockado não valida queries LINQ-to-SQL reais nem mapeamentos — testaria apenas que o código chama métodos do mock, não que a persistência funciona de fato.

### Alternative: Testes de API sempre contra o processo real hospedado (não `WebApplicationFactory`)

Reason rejected: mais lento e frágil (exige gerenciar portas, subir/derrubar processo) para o que é essencialmente uma verificação de pipeline HTTP — esse nível de realismo é reservado ao Harness (ADR conceitual abaixo), não aos testes de integração de rotina.

## Consequences

### Positive

- Testes de Infrastructure/API têm alta fidelidade em relação ao comportamento real de persistência.
- Pirâmide de testes clara por camada, alinhada à estrutura de projetos definida em ADR-001.
- TDD é viável em todas as camadas sem exigir infraestrutura pesada (SQLite em memória é rápido o suficiente para o ciclo red-green-refactor).

### Negative

- Testes de Infrastructure/API são um pouco mais lentos que se usassem o provider InMemory — custo aceito em troca de fidelidade e detecção real de bugs de constraint.

## Requirements Impacted

OPT-002, NFR-001, NFR-005

## Ambiguities Resolved

None.

## SDD Implications

- Definir a convenção de nomenclatura e organização de arquivos de teste por projeto.
- Definir o mecanismo exato de isolamento de dados entre testes de Infrastructure/API (ex.: nova conexão SQLite por teste vs. por classe).
- Definir quais casos de uso/cenários específicos cada camada de teste deve cobrir no mínimo.
