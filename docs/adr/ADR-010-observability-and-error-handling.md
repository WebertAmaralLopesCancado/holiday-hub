# ADR-010 — Observability and Error Handling

## Status

Accepted

## Date

2026-07-15

## Context

Boas práticas de tratamento de erros e logs são citadas explicitamente como diferencial (OPT-001) e se relacionam ao critério de avaliação "Boas práticas de desenvolvimento" (EVAL-003). É necessário decidir um nível de observabilidade proporcional a um teste técnico — sem introduzir uma stack externa de monitoramento.

## Decision

- **Logging:** `ILogger<T>` (abstração nativa do .NET) com logging estruturado, usado em Api, Worker e Infrastructure. Nenhuma ferramenta de agregação de logs externa é introduzida.
- **Tratamento global de erros na API:** middleware de exceção nativo do ASP.NET Core 8 (`UseExceptionHandler` + `AddProblemDetails()`), retornando respostas de erro no formato **RFC 7807 Problem Details**.
- **Health checks:** endpoint básico de health check (`Microsoft.Extensions.Diagnostics.HealthChecks`), incluindo verificação de conectividade com o banco de dados. Este endpoint é um consumidor concreto do check "API running" do Harness (ADR-009).
- **Nenhuma stack externa de observabilidade é adotada** (sem exportação para Grafana, Jaeger, ELK, Application Insights ou similares).

## Rationale

Todas as escolhas usam exclusivamente recursos nativos do ASP.NET Core 8, sem dependências adicionais — proporcional ao escopo de um teste técnico avaliado por qualidade de código e boas práticas (EVAL-002, EVAL-003), não por operação de uma stack de produção. Problem Details foi escolhido por ser o formato padrão (RFC 7807) já suportado nativamente pelo framework, produzindo respostas de erro consistentes e legíveis sem código customizado de serialização de erro. Health checks foram incluídos não como demonstração isolada, mas porque servem a um consumidor concreto e já decidido: o check de "API rodando" do Harness (ADR-009) — cumprindo a regra de decisão #6 (um padrão só é adotado quando resolve um problema concreto).

## Alternatives Considered

### Alternative: OpenTelemetry com exportação para um backend de observabilidade (Grafana, Jaeger, etc.)

Reason rejected: exigiria infraestrutura externa adicional para o avaliador rodar (coletor, backend de métricas/traces) — desproporcional ao escopo e ao critério avaliado, que é qualidade de log/tratamento de erro no código, não uma stack de observabilidade operacional.

### Alternative: Middleware de exceção customizado (sem Problem Details nativo)

Reason rejected: reimplementaria, com código próprio, um formato de erro que o ASP.NET Core 8 já oferece nativamente e de forma padronizada — esforço sem benefício.

### Alternative: Nenhum health check

Reason rejected: o Harness precisa de um jeito determinístico e simples de verificar "a API está rodando e consegue falar com o banco" — um health check nativo resolve isso com poucas linhas de configuração, evitando que o Harness precise inferir isso indiretamente por meio de uma chamada de negócio.

## Consequences

### Positive

- Tratamento de erros consistente e padronizado em toda a API, sem código de infraestrutura customizado.
- Health check fornece um ponto de verificação claro e reutilizável pelo Harness.
- Nenhuma dependência de infraestrutura externa para rodar ou avaliar o projeto.

### Negative

- Sem uma stack de observabilidade externa, não há retenção de logs entre execuções nem correlação distribuída — aceito como fora de escopo para um teste técnico.

## Requirements Impacted

OPT-001, NFR-001, NFR-003

## Ambiguities Resolved

None.

## SDD Implications

- Definir o formato exato dos logs estruturados (campos, níveis de log por cenário).
- Definir o payload de resposta do endpoint de health check.
- Definir o mapeamento de exceções de domínio/aplicação para códigos de status HTTP no Problem Details.
