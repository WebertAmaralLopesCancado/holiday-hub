# ADR-005 — Worker Execution and External API Integration

## Status

Accepted

## Date

2026-07-15

## Context

O documento exige um Worker/Background Service que consuma "periodicamente" a API externa (FR-005, INT-002), sem definir a periodicidade exata (**AQ-002**). A API externa (`http://dadosbr.github.io/feriados/nacionais.json`, **AQ-005**) é servida via HTTP simples, e o documento não define o comportamento esperado quando essa API estiver indisponível ou retornar um payload inválido (**AQ-006**).

## Decision

- O Worker é implementado como um **.NET 8 `BackgroundService`**, hospedado no projeto `HolidayHub.Worker` (Generic Host), e não como um serviço/microserviço com topologia de implantação própria — o requisito pede um processo de sincronização, não um sistema distribuído (ver ADR-001).
- **Execução:** ao iniciar, o Worker executa uma sincronização imediata (para que o avaliador veja dados populados sem esperar o primeiro intervalo), e então repete a sincronização em um **intervalo periódico configurável**, usando `PeriodicTimer` dentro de `ExecuteAsync(CancellationToken)`.
- **Configuração do intervalo:** o intervalo de sincronização é lido de configuração (`appsettings.json` / variável de ambiente), nunca fixado em código. Um valor padrão de baixa frequência é assumido (proporcional à natureza de dados de feriados nacionais, que mudam raramente), com o valor exato definido em SDD.
- **CancellationToken:** propagado para o `PeriodicTimer.WaitForNextTickAsync` e para as chamadas HTTP subjacentes, garantindo que o encerramento do host (`StopAsync`) interrompa cooperativamente uma sincronização em andamento, sem necessidade de lógica de shutdown customizada além do mecanismo padrão do Generic Host.
- **Integração HTTP:** o cliente da API externa é um **Typed HttpClient registrado via `HttpClientFactory`** (`AddHttpClient<IExternalHolidayApiClient, ...>()`), com **timeout explícito** configurado (não o padrão implícito do `HttpClient`).
- **HTTP simples (resolve AQ-005):** a API externa é consumida como está, via HTTP (não HTTPS), sem exigir upgrade de protocolo, proxy ou tratamento especial de transporte — não há dado sensível envolvido (feriados nacionais são informação pública) e a fonte é fixa e conhecida. O único cuidado arquitetural decorrente é tratar essa chamada como uma dependência externa não confiável quanto à disponibilidade, coberto pelos itens de resiliência abaixo.
- **Resiliência:** é usada a biblioteca **`Microsoft.Extensions.Http.Resilience`** (baseada em Polly v8, nativa do ecossistema .NET 8) para aplicar uma política simples de retry com backoff para falhas transitórias (timeouts, erros 5xx, falhas de rede).
- **Circuit Breaker é rejeitado** como desnecessário neste contexto (ver Rationale).
- **Indisponibilidade da API externa ou payload inválido:** após esgotar as tentativas de retry, ou ao detectar um payload que não pode ser desserializado/validado, o Worker registra um erro estruturado (log) e **encerra aquele ciclo de sincronização sem persistir dados parciais e sem derrubar o processo**. A próxima tentativa ocorre apenas no próximo intervalo agendado. A API HTTP (FR-002/003/004) permanece disponível independentemente do estado da fonte externa, pois opera sobre os dados já persistidos.

## Rationale

`PeriodicTimer` foi escolhido por ser a forma idiomática em .NET 8 de implementar execução periódica dentro de um `BackgroundService`, superior a loops manuais com `Task.Delay` (tratamento de cancelamento mais direto, sem drift acumulado). A execução imediata no startup é uma decisão pragmática para tornar o sistema demonstrável assim que iniciado, sem exigir que o avaliador espere o primeiro intervalo configurado.

Tornar o intervalo configurável (em vez de fixo em código) segue diretamente a instrução da Área F ("não fixe regras operacionais importantes diretamente no código quando puderem ser configuradas") e evita recompilação para ajustar um parâmetro puramente operacional.

`Microsoft.Extensions.Http.Resilience` foi preferido a Polly "puro" porque é a integração oficial e nativa do ecossistema .NET 8 com `HttpClientFactory`, reduzindo código de integração manual e mantendo a política de resiliência configurável e centralizada.

Circuit Breaker foi avaliado e rejeitado: esse padrão existe para proteger um sistema de chamadas em alto volume/concorrência contra uma dependência degradada, evitando sobrecarregá-la com novas tentativas enquanto ela se recupera. Aqui, o Worker é um único chamador periódico (uma tentativa de sincronização por intervalo, não centenas de requisições concorrentes) — o próprio intervalo de execução já espaça naturalmente as tentativas subsequentes, cumprindo o mesmo papel prático de um circuit breaker sem o custo de configurar e manter estados (aberto/fechado/half-open). Adicionar um circuit breaker aqui seria overengineering (regra de decisão #8) para um volume de chamadas que não o justifica.

## Alternatives Considered

### Alternative: Cron Job / Hangfire / Quartz.NET para agendamento

Descrição: usar uma biblioteca de agendamento externa em vez do `BackgroundService` + `PeriodicTimer` nativos.

Reason rejected: o requisito é satisfeito integralmente pelas primitivas nativas do .NET 8 Generic Host; introduzir uma biblioteca de agendamento externa (com sua própria infraestrutura de persistência de jobs, no caso do Hangfire) resolveria um problema de agendamento complexo (múltiplos jobs, retries por job, dashboard) que não existe aqui — apenas um único job recorrente.

### Alternative: Polly "puro" (sem `Microsoft.Extensions.Http.Resilience`)

Reason rejected: exigiria mais código de integração manual com `HttpClientFactory` (handlers customizados) para o mesmo resultado; a biblioteca de resiliência nativa do .NET 8 já encapsula essa integração de forma testada e documentada pelo próprio ecossistema.

### Alternative: Circuit Breaker (Polly `CircuitBreakerStrategy`)

Reason rejected: ver Rationale — não há volume de chamadas concorrentes que justifique proteção contra sobrecarga da dependência externa; o intervalo periódico já limita naturalmente a frequência de tentativas.

### Alternative: Ignorar falhas silenciosamente (sem log, sem tratamento explícito)

Reason rejected: contradiria diretamente OPT-001 (tratamento de erros e logs como diferencial explícito) e tornaria impossível diagnosticar falhas de sincronização durante avaliação.

## Consequences

### Positive

- Sincronização periódica configurável sem necessidade de recompilar a aplicação para ajustar frequência.
- Falhas transitórias da API externa são absorvidas automaticamente por retry, reduzindo sincronizações perdidas por instabilidade momentânea.
- API HTTP permanece operacional mesmo se a fonte externa estiver fora do ar, preservando NFR-005.

### Negative

- Sem circuit breaker, uma indisponibilidade prolongada da API externa gera tentativas de retry a cada intervalo — aceitável dado o baixo volume (uma sincronização por intervalo, tipicamente de baixa frequência).
- Falhas de payload inválido descartam o ciclo inteiro (sem processamento parcial) — uma escolha deliberada para evitar persistência inconsistente, ao custo de não aproveitar registros válidos de um payload parcialmente corrompido.

## Requirements Impacted

FR-005, INT-001, INT-002, DATA-002, OPT-001

## Ambiguities Resolved

AQ-002, AQ-005, AQ-006

## SDD Implications

- Definir o valor padrão exato do intervalo de sincronização e o nome da chave de configuração.
- Definir o número de tentativas de retry, o algoritmo de backoff e o timeout exato da chamada HTTP.
- Definir o formato e conteúdo dos logs estruturados emitidos em cada cenário (sucesso, falha transitória, falha definitiva, payload inválido).
- Confirmar o schema real do payload de `nacionais.json` para validação de payload.
