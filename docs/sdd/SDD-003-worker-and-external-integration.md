# SDD-003 — Worker and External Integration

## Status

Approved for Task Decomposition

## Purpose

Especificar o ciclo de execução do Worker, a integração HTTP com a API externa de feriados nacionais, o mapeamento do payload real observado para a entidade `Holiday`, e o comportamento de resiliência/erro.

## Requirements

FR-005, INT-001, INT-002, DATA-002, OPT-001

## Architecture Decisions

ADR-004 (Holiday Identity and Synchronization Strategy), ADR-005 (Worker Execution and External API Integration), ADR-007 (Date Representation)

## Scope

- Ciclo de execução do `BackgroundService` (startup imediato + intervalo periódico configurável).
- Cliente HTTP tipado para a API externa (`IExternalHolidayApiClient`, porta definida em SDD-001).
- Mapeamento do payload real (`nacionais.json`) para o modelo resolvido consumido por `IHolidaySynchronizationService` (SDD-001).
- Política de timeout/retry para a chamada HTTP externa.
- Comportamento em caso de indisponibilidade da API externa ou payload inválido.
- Logs emitidos pelo Worker.

## Out of Scope

- Regras de upsert/proteção de edição manual em si (definidas em SDD-001; este documento apenas produz a lista de feriados resolvidos que alimenta essas regras).
- Schema/transação de persistência (SDD-002).
- Contratos HTTP da API de gerenciamento (SDD-004) — este SDD trata do consumo da API **externa**, não da API do próprio HolidayHub.

## External Payload Validation

O payload real de `http://dadosbr.github.io/feriados/nacionais.json` foi obtido e inspecionado nesta etapa (HTTP 200, JSON array). Estrutura observada, consistente em todos os 9 registros da amostra:

```json
[
  {
    "date": "01/01",
    "title": "Confraternização Universal",
    "description": "...",
    "legislation": "Lei nº 10.607, de 19 de dezembro de 2002 - ...",
    "type": "feriado",
    "startTime": "",
    "endTime": "",
    "variableDates": {}
  },
  {
    "date": "",
    "title": "Sexta-Feira da Paixão",
    "description": "...",
    "legislation": "Lei nº 9.093, de 12 de setembro de 1995 - ...",
    "type": "feriado",
    "startTime": "",
    "endTime": "",
    "variableDates": {
      "2015": "03/04", "2016": "25/03", "2017": "14/04",
      "2018": "30/03", "2019": "19/04", "2020": "10/04"
    }
  }
]
```

Atributos confirmados (todos presentes em todos os registros da amostra): `date` (string, formato `DD/MM` ou vazio), `title` (string), `description` (string), `legislation` (string), `type` (string, valor observado: `"feriado"`), `startTime` (string, sempre vazio na amostra), `endTime` (string, sempre vazio na amostra), `variableDates` (objeto, vazio `{}` para feriados fixos ou mapa `"AAAA" -> "DD/MM"` para feriados móveis).

**Achado crítico (⚠ ver Architecture Review Required em SDD-001):** o campo `date` **não contém ano** para feriados fixos (ex.: `"25/12"`), e feriados móveis não têm `date` direta — apenas o mapa `variableDates`, cuja amostra observada cobre apenas até `"2020"` (não contém o ano corrente do calendário no momento desta análise). Isso significa que a API externa, isoladamente, **não fornece uma data completa e persistível** sem uma etapa de resolução de ano — algo que nenhum ADR previu explicitamente antes desta validação. As regras BR-002 a BR-004 abaixo definem essa resolução como a interpretação mínima e não presumida adotada por esta especificação, pendente de confirmação arquitetural formal.

## Design

### Ciclo de execução

O Worker (`BackgroundService`) executa uma sincronização imediatamente ao iniciar (`ExecuteAsync`), e então aguarda o intervalo configurado via `PeriodicTimer` antes de repetir — indefinidamente, até que o `CancellationToken` do host seja sinalizado (ADR-005).

### Integração HTTP

`IExternalHolidayApiClient` (porta definida em SDD-001) é implementado como um Typed HttpClient registrado via `HttpClientFactory`, apontando para a URL configurada (default: `http://dadosbr.github.io/feriados/nacionais.json`). Timeout e retry são aplicados via `Microsoft.Extensions.Http.Resilience` (ADR-005).

### Mapeamento (resolução de data)

Para cada registro do payload externo, no início de um ciclo de sincronização com ano corrente `Y` (ano do relógio do sistema no momento do ciclo):

1. Se `date` não é vazio: interpretar como `DD/MM`, combinar com o ano `Y`, produzindo `DateOnly(Y, MM, DD)`.
2. Se `date` é vazio: procurar a chave `"Y"` (o ano corrente como string) em `variableDates`. Se existir, interpretar o valor como `DD/MM` e combinar com `Y`, produzindo `DateOnly(Y, MM, DD)`.
3. Se `date` é vazio e `variableDates` não contém a chave `"Y"`: o registro **não é resolvido** neste ciclo — é excluído do lote a ser sincronizado (SDD-001 BR-006) e um aviso é logado.

O resultado de um ciclo é, portanto, uma lista de feriados resolvidos (com `Date` completa) — apenas essa lista é entregue a `IHolidaySynchronizationService.SynchronizeAsync` (SDD-001).

**Nota sobre múltiplos anos:** cada ciclo resolve apenas a ocorrência do ano corrente (não pré-popula anos futuros). Consequentemente, se o Worker permanecer em execução ao longo de múltiplas viradas de ano, a tabela acumulará uma linha por feriado **por ano** (ex.: `2026-12-25`/"Natal" e, no ano seguinte, `2027-12-25`/"Natal" como um registro distinto) — consequência esperada da chave natural Data+Nome (ADR-004) combinada com a ausência de ano na fonte externa, não um defeito. Este comportamento não precisa ser exercitado no Harness (SDD-006), cujos checks operam dentro de um único ano corrente.

### Resiliência e tratamento de erro

Falhas transitórias (timeout, erro de rede, HTTP 5xx) são retentadas com backoff exponencial até o número máximo de tentativas configurado. Esgotadas as tentativas, ou se o payload não puder ser desserializado como o array de objetos esperado, o ciclo é abandonado sem persistir dados (nenhuma transação de SDD-002 é iniciada/commitada), um erro é logado, e a próxima tentativa ocorre apenas no próximo intervalo agendado (ADR-005).

## Components

- `HolidayHub.Worker` (host `BackgroundService`).
- `ExternalHolidayApiClient` (implementação de `IExternalHolidayApiClient`).
- `ExternalHolidayDto` (modelo de desserialização 1:1 com o JSON externo, antes do mapeamento/resolução).
- Serviço de mapeamento/resolução de data (converte `ExternalHolidayDto` + ano corrente em um modelo resolvido consumido por `IHolidaySynchronizationService`).

## Data and Contracts

### `ExternalHolidayDto` (desserialização bruta do payload externo)

| Property | Type | Nullable | Source JSON key |
|----------|------|----------|-------------------|
| `Date` | `string` | No (pode ser vazio) | `date` |
| `Title` | `string` | No | `title` |
| `Description` | `string` | No (pode ser vazio) | `description` |
| `Legislation` | `string` | No (pode ser vazio) | `legislation` |
| `Type` | `string` | No (pode ser vazio) | `type` |
| `StartTime` | `string` | No (pode ser vazio) | `startTime` — não persistido (ver SDD-001) |
| `EndTime` | `string` | No (pode ser vazio) | `endTime` — não persistido (ver SDD-001) |
| `VariableDates` | `IDictionary<string, string>` | No (pode ser vazio) | `variableDates` — usado apenas para resolução, não persistido |

### Configuração

| Setting | Default | Purpose |
|---------|---------|---------|
| `Worker:ExternalApi:BaseUrl` | `http://dadosbr.github.io/feriados/nacionais.json` | URL da API externa (INT-001). |
| `Worker:ExternalApi:TimeoutSeconds` | `10` | Timeout da chamada HTTP. |
| `Worker:ExternalApi:MaxRetryAttempts` | `3` | Tentativas de retry em falha transitória. |
| `Worker:ExternalApi:RetryBackoffSeconds` | `2` | Base do backoff exponencial (2s, 4s, 8s). |
| `Worker:SyncIntervalHours` | `24` | Intervalo entre ciclos de sincronização (ADR-005/AQ-002). |

## Business Rules

- **BR-001**: O Worker executa uma sincronização imediatamente ao iniciar, sem aguardar o primeiro intervalo configurado.
- **BR-002**: Para um registro com `date` não vazio, a data resolvida é `DD/MM` (do registro) combinado com o ano corrente do ciclo.
- **BR-003**: Para um registro com `date` vazio e `variableDates` contendo o ano corrente, a data resolvida é o valor `DD/MM` dessa entrada combinado com o ano corrente.
- **BR-004**: Para um registro com `date` vazio e `variableDates` sem entrada para o ano corrente, o registro é excluído do lote do ciclo atual e um aviso é logado identificando `title` e o ano ausente.
- **BR-005**: `Name` (da entidade `Holiday`) é mapeado verbatim de `title`, sem transformação além de trim.
- **BR-006**: `Description`, `Legislation`, `Type` são mapeados verbatim das respectivas chaves do payload.
- **BR-007**: `startTime`, `endTime` e o mapa bruto `variableDates` não são persistidos (ver SDD-001).
- **BR-008**: Ciclos de sincronização subsequentes ocorrem a cada `Worker:SyncIntervalHours` horas (default `24`), medidos via `PeriodicTimer` a partir do término do ciclo anterior.
- **BR-009**: Chamadas HTTP à API externa usam timeout de `Worker:ExternalApi:TimeoutSeconds` segundos (default `10`).
- **BR-010**: Falhas transitórias são retentadas até `Worker:ExternalApi:MaxRetryAttempts` vezes (default `3`) com backoff exponencial de base `Worker:ExternalApi:RetryBackoffSeconds` segundos (default `2`).
- **BR-011**: Esgotadas as tentativas de retry, ou payload inválido, o ciclo termina sem persistir dados; erro é logado; próxima tentativa apenas no próximo intervalo.
- **BR-012**: Ao receber sinal de encerramento (`CancellationToken`), uma operação em andamento é cancelada cooperativamente sem deixar escrita parcial persistida.

## Error Scenarios

| Scenario | Expected Behavior |
|----------|--------------------|
| API externa retorna HTTP 5xx repetidamente | Retry até o máximo configurado (BR-010); esgotado, ciclo abandonado sem persistir (BR-011); erro logado. |
| API externa não responde (timeout) | Mesmo tratamento de falha transitória (BR-010/BR-011). |
| Payload retornado não é um array JSON válido / não corresponde ao formato esperado | Ciclo abandonado sem persistir; erro logado; processo não é encerrado. |
| Feriado móvel sem entrada de `variableDates` para o ano corrente | Registro específico ignorado neste ciclo (BR-004); demais feriados do ciclo não são afetados; aviso logado. |
| Encerramento do host durante um ciclo em andamento | Operação cancelada cooperativamente; nenhuma escrita parcial persiste (consistente com SDD-002 BR-004). |

## Acceptance Criteria

- **AC-001**: Dado que o Worker inicia, quando o host é iniciado, então um ciclo de sincronização é executado imediatamente, sem aguardar o intervalo configurado.
- **AC-002**: Dado `Worker:SyncIntervalHours=24` (default), quando um ciclo termina, então o próximo ciclo é agendado para 24 horas depois.
- **AC-003**: Dado um registro com `date="25/12"` e ano corrente do ciclo `2026`, quando mapeado, então a `Date` resolvida é `DateOnly(2026, 12, 25)`.
- **AC-004**: Dado um registro com `date=""` e `variableDates={"2026":"03/04"}`, quando mapeado no ciclo do ano `2026`, então a `Date` resolvida é `DateOnly(2026, 4, 3)`.
- **AC-005**: Dado um registro com `date=""` e `variableDates` sem a chave `"2026"`, quando o ciclo do ano `2026` executa, então nenhum registro é inserido/atualizado para esse feriado, e um log de aviso identifica o `title` e o ano ausente.
- **AC-006**: Dado que a API externa retorna HTTP 500 em todas as tentativas configuradas, quando o ciclo executa, então nenhum dado é persistido, um erro é logado, e o processo do Worker continua em execução (não é encerrado).
- **AC-007**: Dado que a API externa não responde dentro do timeout configurado, quando o ciclo executa, então ocorrem tentativas de retry até o máximo configurado antes de o ciclo ser abandonado.
- **AC-008**: Dado que a API externa retorna um corpo que não é um JSON válido no formato esperado, quando o parsing falha, então o ciclo termina sem persistir dados parciais e um erro é logado.
- **AC-009**: Dado que um sinal de encerramento é recebido durante um ciclo em andamento, quando `StopAsync` é invocado, então a operação em andamento é cancelada cooperativamente e nenhuma escrita parcial é commitada.

## TDD Expectations

Testes deverão ser escritos antes da implementação para:

- Mapeamento de data para os três casos de BR-002/BR-003/BR-004 (feriado fixo, feriado móvel resolvido, feriado móvel não resolvido), usando dados de exemplo derivados do payload real observado.
- Comportamento de retry/timeout do cliente HTTP, usando um `HttpMessageHandler` fake (sem chamada de rede real).
- Comportamento do ciclo diante de payload inválido (JSON malformado ou schema inesperado).
- Comportamento de cancelamento cooperativo do ciclo (`CancellationToken` sinalizado durante a execução).
- Execução imediata no startup e agendamento do próximo ciclo (pode ser testado com um `PeriodicTimer` ou abstração de tempo controlável em teste).

## Harness Evidence

- **HC-004**: Provar que, ao iniciar o Worker apontando para a API externa real, o banco de dados é populado com os feriados fixos resolvíveis para o ano corrente.
- **HC-005**: Provar que executar o ciclo de sincronização duas vezes seguidas não altera a contagem de registros persistidos (idempotência).
- **HC-006**: Provar que um feriado móvel sem entrada de `variableDates` para o ano corrente é ignorado sem interromper o ciclo nem derrubar o processo, e que um log de aviso é emitido.

## Dependencies

- Depende de: SDD-001 (`IExternalHolidayApiClient`, `IHolidaySynchronizationService`, regras de upsert/proteção de edição manual).
- Depende de: SDD-002 (persistência transacional do lote resolvido).
- É insumo para: SDD-006 (Harness executa este Worker contra a API externa real ou um fake controlado).
