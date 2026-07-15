# ADR-004 — Holiday Identity and Synchronization Strategy

## Status

Accepted

## Date

2026-07-15

## Context

Existem duas ambiguidades interligadas ainda não resolvidas:

- **AQ-003**: qual comportamento adotar quando um feriado já existente é encontrado durante uma nova sincronização (upsert, ignorar, duplicar, sobrescrever)?
- **AQ-004**: qual é a estratégia de identificação única de um feriado (GUID, integer identity, data, data+nome)?

Adicionalmente, **AQ-007** (edição local vs. sincronização) depende diretamente da resposta a estas duas questões, e é resolvida aqui em conjunto por serem decisões acopladas: a estratégia de deduplicação só é idempotente se a identidade natural e a precedência de edição estiverem definidas juntas.

O Worker executa periodicamente (FR-005/INT-002) e persiste automaticamente (DATA-002) os dados retornados pela API externa, que não expõe um identificador estável próprio — apenas atributos como data, nome e tipo do feriado.

## Decision

- **Identidade técnica (surrogate key):** `int` autoincremento, gerado pelo banco de dados. GUID é rejeitado por não resolver nenhum problema concreto neste contexto (ver Alternatives).
- **Identidade natural (chave de deduplicação):** combinação de **Data + Nome** do feriado, conforme retornados pela API externa. Um índice único é aplicado sobre essa combinação no banco de dados.
- **Estratégia de sincronização: upsert idempotente.** Para cada feriado retornado pela API externa, o Worker busca um registro existente pela chave natural (Data + Nome):
  - Se não existir, insere um novo registro.
  - Se existir, atualiza os campos mutáveis do registro **exceto quando o registro estiver marcado como editado manualmente** (ver próximo ponto).
  - Executar o Worker múltiplas vezes com o mesmo payload de origem não cria duplicatas nem falha — a sincronização é idempotente.
- **Precedência de edição manual (resolve AQ-007):** a entidade `Holiday` possui um indicador de origem/estado (ex.: `IsManuallyModified: bool`, nome exato definido em SDD). Esse indicador é definido como `true` sempre que o registro é alterado através do endpoint de edição manual (FR-003). Quando o Worker encontra, pela chave natural, um registro com `IsManuallyModified = true`, ele **não sobrescreve os campos mutáveis desse registro** — a edição manual tem precedência sobre a sincronização automática subsequente. Registros ainda não editados manualmente continuam sendo livremente atualizados pela sincronização.

## Rationale

Chave natural Data+Nome foi escolhida porque é o único par de atributos derivável diretamente do payload da API externa (que não expõe um ID próprio) capaz de identificar uma ocorrência específica de feriado sem risco de colisão indevida entre feriados distintos que caiam na mesma data. Usar apenas a data como chave natural arriscaria mesclar, silenciosamente, dois feriados distintos que coincidissem na mesma data.

Identidade técnica `int` autoincremento foi escolhida por simplicidade (regra de decisão #8: evitar overengineering): não há necessidade de geração de identificadores fora do banco de dados, nem cenário distribuído que justifique GUID. Um identificador numérico também é mais legível em URLs de API (`GET /holidays/{id}`) para fins de demonstração e teste manual pelo avaliador.

A estratégia de upsert com proteção de edição manual (opção 3 do conjunto de alternativas do prompt: "registrar origem e proteção de alteração manual") foi escolhida por ser a solução mínima que resolve o conflito real entre FR-003 (edição manual deve existir e fazer sentido) e FR-005/DATA-002 (sincronização automática deve continuar ocorrendo). Sem essa proteção, o endpoint de edição (FR-003) seria funcionalmente inútil, pois qualquer alteração manual seria apagada na sincronização seguinte — isso comprometeria diretamente NFR-005 (funcionamento correto da aplicação) e a demonstração de CRUD completo ao avaliador.

## Alternatives Considered

### Alternative: GUID como identidade técnica

Descrição: usar `Guid` como chave primária, gerada no momento da criação da entidade.

Reason rejected: não existe geração distribuída de identificadores nem necessidade de pré-gerar IDs no cliente antes da persistência neste teste técnico. GUID adicionaria complexidade de leitura (URLs menos legíveis) sem resolver nenhum problema concreto — violação direta da regra de decisão #6.

### Alternative: Data como única chave natural

Reason rejected: risco de colisão entre feriados distintos na mesma data (ex.: feriados municipais/estaduais futuros, ou eventuais duplicidades na fonte externa), o que causaria perda silenciosa de dados durante o upsert.

### Alternative: Sincronização sempre sobrescreve (Opção 1)

Reason rejected: torna o endpoint de edição manual (FR-003) sem efeito prático após a próxima sincronização, contradizendo a expectativa de que um CRUD completo permita edições persistentes.

### Alternative: Sincronização nunca atualiza registros existentes (Opção 2)

Reason rejected: impediria que correções legítimas feitas na fonte externa (ex.: correção de nome) chegassem a registros já sincronizados anteriormente que nunca foram editados manualmente, contrariando o espírito de "persistir automaticamente os dados retornados pela API" (DATA-002) de forma contínua.

### Alternative: Estratégia de merge campo a campo (Opção 4)

Descrição: mesclar campos individualmente entre o valor local editado e o valor da fonte externa, com regras de prioridade por campo.

Reason rejected: nenhuma regra de negócio concreta no documento fonte define como esse merge deveria ocorrer campo a campo; implementar isso exigiria inventar regras não solicitadas, aumentando complexidade sem requisito que a sustente (overengineering, regra #8).

## Consequences

### Positive

- Sincronizações repetidas são seguras e idempotentes — pré-requisito para qualquer Harness que execute o Worker múltiplas vezes.
- Edições manuais feitas via API permanecem visíveis e estáveis, tornando o CRUD demonstrável de ponta a ponta.
- Identidade técnica simples facilita testes manuais e leitura de URLs pelo avaliador.

### Negative

- Um registro marcado como editado manualmente nunca mais recebe atualizações automáticas da fonte externa para os mesmos campos, mesmo que a fonte externa corrija um dado desatualizado — trade-off aceito porque não há um requisito que peça reconciliação automática desse conflito.
- Se a fonte externa alterar o nome de um feriado existente, a chave natural muda e o upsert tratará isso como um novo registro (não como uma atualização do anterior) — comportamento aceito como consequência direta da ausência de um identificador estável na API externa; deve ser documentado como suposição a confirmar em SDD.

## Requirements Impacted

FR-001, FR-003, FR-005, DATA-001, DATA-002

## Ambiguities Resolved

AQ-003, AQ-004, AQ-007

## SDD Implications

- Confirmar, a partir do payload real de `nacionais.json`, os atributos disponíveis para compor a chave natural (Data, Nome, e eventual campo de tipo).
- Definir o nome exato e o tipo do indicador de origem/edição manual na entidade e no schema.
- Definir o comportamento exato de resposta da API quando uma tentativa de criação manual colidir com a chave natural de um registro existente.

## Architecture Review

### Trigger

Durante a criação de SDD-001 e SDD-003, o payload real de `http://dadosbr.github.io/feriados/nacionais.json` foi obtido e inspecionado (não apenas assumido). A inspeção revelou que a API externa não fornece uma data completa (com ano): feriados fixos retornam apenas `"DD/MM"` (ex.: `"25/12"`), e feriados móveis retornam `date` vazio, apenas um mapa `variableDates` de anos históricos (a amostra observada cobre até 2020, sem garantia de conter o ano corrente). Isso levantou a questão de saber se a chave natural Data+Nome, tal como definida acima, permanecia válida uma vez que "Data" exigiria uma etapa de resolução de ano não prevista nesta decisão original.

### Reviewed Decision

A chave natural **permanece Data + Nome, sem alteração**. Fica formalmente esclarecido que, neste contexto, "Data" é sempre a `DateOnly` **já resolvida** para um ano de sincronização (`SyncYear`) específico — nunca o valor bruto retornado pela fonte (`"DD/MM"` ou uma entrada de `variableDates`). A determinação de `SyncYear` e a mecânica de resolução (feriado fixo vs. móvel, ano ausente, formato inválido) são definidas em **ADR-005 (revisado)**.

Consequência explicitamente confirmada — **mudança de ano**: como cada ciclo de sincronização resolve a ocorrência apenas para o `SyncYear` daquele ciclo, o mesmo feriado (mesmo `Name`) produz uma nova combinação de chave natural a cada ano civil (`Date` diferente), resultando em uma **nova linha inserida**, não em uma atualização da linha do ano anterior. Este é o comportamento correto e esperado desta arquitetura — cada linha representa a ocorrência de um feriado em um ano civil específico — e não compromete a idempotência: reexecutar a sincronização para o mesmo `SyncYear` continua encontrando e tratando corretamente os registros já existentes daquele ano (upsert idempotente, ver Decision acima), e a transição para um novo `SyncYear` naturalmente insere novos registros em vez de colidir com os do ano anterior.

Consequência já registrada permanece válida sem alteração: se a fonte externa renomear um feriado (`title`/`Name` muda), a chave natural muda e o upsert trata isso como um novo registro — comportamento inalterado por esta revisão.

### Impact

- **SDD-001**: `IHolidaySynchronizationService.SynchronizeAsync` passa a receber `syncYear` como parâmetro explícito (não mais implícito). Business Rules e Acceptance Criteria atualizados para tornar explícita a semântica de "Data resolvida por `SyncYear`" e para cobrir o cenário de transição de ano.
- **SDD-003**: mantém a lógica de resolução já especificada provisoriamente (feriado fixo/móvel/ano ausente), agora formalmente respaldada por esta revisão e por ADR-005 (revisado); passa a repassar `syncYear` explicitamente ao invocar o caso de uso de sincronização.
- **Implementação futura**: nenhuma mudança de schema (a coluna `Date` e o índice único `(Date, Name)` definidos em SDD-002 permanecem exatamente como especificados).
