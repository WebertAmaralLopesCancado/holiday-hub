# ADR-007 — Date Representation

## Status

Accepted

## Date

2026-07-15

## Context

O documento não define o timezone de referência nem o formato de representação das datas dos feriados (**AQ-011**). Um feriado nacional é, conceitualmente, uma data civil (o dia inteiro, independentemente de fuso horário) — mas o domínio .NET oferece múltiplos tipos capazes de representar datas (`DateTime`, `DateTimeOffset`, `DateOnly`), cada um com semânticas distintas quanto a hora e fuso.

## Decision

- O tipo **`DateOnly`** é usado para representar a data do feriado em todas as camadas onde isso é relevante: entidade de Domain, mapeamento de persistência (coluna `DATE` no SQLite via suporte nativo do EF Core 8) e contrato HTTP.
- No contrato HTTP (request/response), a data é representada como uma **string no formato ISO-8601 de data pura (`yyyy-MM-dd`), sem componente de hora e sem offset de fuso horário**.
- **Nenhuma conversão de timezone é realizada em nenhuma camada do sistema** para a data do feriado — ela é tratada como uma data civil agnóstica de fuso horário do início ao fim (fonte externa → Worker → banco de dados → API → frontend).

## Rationale

Um feriado nacional não tem um "instante" associado — não faz sentido perguntar "que horas é o feriado" ou "em qual fuso horário". `DateTime`/`DateTimeOffset` carregam semântica de instante no tempo (hora + possivelmente fuso) que não existe neste domínio, e o uso incorreto de `DateTime` com componente de hora zerado é uma fonte clássica de bugs de off-by-one-day quando há qualquer conversão UTC/local envolvida (ex.: serialização que assume UTC e desloca a data ao converter para o fuso do cliente). `DateOnly` (nativo desde .NET 6, com suporte de primeira classe no EF Core 8 e mapeamento direto para tipo `DATE` em SQLite) elimina essa classe inteira de bug por construção, e comunica a intenção do domínio com precisão: isto é uma data civil, não um instante.

## Alternatives Considered

### Alternative: `DateTime` com hora zerada (meia-noite)

Reason rejected: introduz um componente de hora que não tem significado no domínio, e cria risco real de deslocamento de um dia ao serializar/desserializar entre fusos horários diferentes (ex.: servidor em UTC, cliente em UTC-3) — exatamente o tipo de ambiguidade que AQ-011 aponta como não resolvida.

### Alternative: `DateTimeOffset`

Reason rejected: adiciona um offset de fuso horário a um conceito (data civil de feriado) que não possui fuso horário associado — resolveria um problema que não existe aqui, apenas trocando uma ambiguidade (fuso não definido) por uma complexidade não necessária (qual offset usar).

## Consequences

### Positive

- Elimina uma classe inteira de bugs de deslocamento de data por fuso horário.
- Contrato HTTP simples e inequívoco (`yyyy-MM-dd`), fácil de testar manualmente e de validar em um Harness.
- Mapeamento direto e nativo no EF Core 8 / SQLite, sem conversores customizados complexos.

### Negative

- Caso uma necessidade futura de horário específico de feriado surgisse (fora do escopo atual), a modelagem precisaria ser revisitada — aceito como não aplicável a este domínio.

## Requirements Impacted

DATA-001, FR-001, UI-002, UI-006

## Ambiguities Resolved

AQ-011

## SDD Implications

- Definir o conversor de serialização JSON exato para `DateOnly` no contrato de API (System.Text.Json).
- Definir o formato esperado de data recebido/enviado pelo frontend Angular e a formatação de exibição no grid.
- Confirmar o formato de data retornado pelo payload de `nacionais.json` e o mapeamento para `DateOnly` no Worker.

## Architecture Review

### Trigger

Mesma validação do payload real descrita em ADR-004/ADR-005 (Architecture Review). A revisão examinou especificamente se a representação `DateOnly` permanecia adequada, dado que a fonte externa não fornece diretamente uma data completa (feriados fixos sem ano; feriados móveis apenas com um mapa de anos históricos).

### Reviewed Decision

A decisão original é **mantida sem alteração**: `Holiday.Date` continua sendo `DateOnly` de ponta a ponta (Domain, persistência, contrato HTTP `yyyy-MM-dd`), sem componente de hora e sem timezone. A revisão esclarece que o problema identificado é de **origem do dado** (a fonte externa não informa o ano) e não de **representação** (uma vez resolvida, a data de um feriado continua sendo, corretamente, uma data civil completa). A etapa de composição do valor `DateOnly` a partir dos insumos da fonte (`DD/MM` + um ano de sincronização) é responsabilidade de ADR-004/ADR-005 (revisados) — nenhuma alternativa (`DateTime`, `DateTimeOffset`, ou uma representação sem ano) se mostrou necessária ou preferível.

### Impact

- Nenhum impacto adicional em SDD-001, SDD-003 ou SDD-004 além do já tratado em ADR-004/ADR-005 (revisados) — o contrato HTTP `yyyy-MM-dd` (SDD-004) e a exibição `dd/MM/yyyy` no frontend (SDD-005) permanecem inalterados.
