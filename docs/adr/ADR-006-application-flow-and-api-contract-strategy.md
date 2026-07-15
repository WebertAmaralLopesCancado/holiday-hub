# ADR-006 — Application Flow and API Contract Strategy

## Status

Accepted

## Date

2026-07-15

## Context

É necessário decidir como API e Worker acionam a lógica de negócio (Application Services vs. CQRS/MediatR), se a API oferece CRUD completo dado o texto ambíguo do documento fonte (**AQ-001**), e onde residem a responsabilidade de paginação (**AQ-008**), filtro por nome (**AQ-009**) e filtro por data (**AQ-010**).

## Decision

- **Fluxo de aplicação:** casos de uso são implementados como **serviços de aplicação simples** (classes com métodos diretos, injetadas via DI), sem barramento de mensagens em processo. Tanto `HolidayHub.Api` quanto `HolidayHub.Worker` chamam os mesmos serviços de `HolidayHub.Application` diretamente.
- **CQRS é rejeitado** como padrão formal (sem separação de modelos de leitura/escrita, sem stacks de comando/consulta distintos).
- **MediatR é rejeitado.**
- **API terá CRUD completo (resolve AQ-001):** a API expõe explicitamente um endpoint de criação (`POST /holidays`), além de consulta, edição e exclusão. A leitura mais ampla e de menor risco do requisito ("Implementar um CRUD completo") prevalece sobre a enumeração mais estreita ("consulta, edição e exclusão"), pois um CRUD completo é estritamente um superconjunto que também satisfaz a leitura restrita, e a criação manual é um caso de uso plausível para um sistema de "gerenciamento de feriados" (ex.: adicionar um feriado regional não coberto pela fonte nacional).
- Endpoints conceituais: `POST /holidays`, `GET /holidays` (lista paginada/filtrada), `GET /holidays/{id}`, `PUT /holidays/{id}`, `DELETE /holidays/{id}`. Contratos de DTO detalhados não são definidos nesta etapa (SDD).
- **Paginação e filtros são responsabilidade do backend (server-side), resolvendo AQ-008/AQ-009/AQ-010.** O endpoint `GET /holidays` aceita query parameters para página, tamanho de página, filtro por nome e filtro por data. O frontend não implementa paginação nem filtragem sobre um conjunto de dados completo carregado localmente — ele delega essa responsabilidade à API, apenas repassando os parâmetros e renderizando o resultado retornado.

## Rationale

Serviços de aplicação simples foram escolhidos porque o domínio é uma única entidade com operações CRUD diretas — não há múltiplos handlers concorrentes, pipeline de comportamentos transversais (validação, logging, transação) que justifique um mediador em processo, nem modelos de leitura/escrita divergentes que justifiquem CQRS. Uma chamada direta a um método de serviço é mais simples de ler, depurar e testar do que uma dispatch via reflection, sem perda de testabilidade (regra #9) — o serviço de aplicação continua sendo uma unidade isolada e mockável.

CRUD completo (incluindo criação manual) foi escolhido como a leitura de menor risco para AQ-001: implementar o superconjunto satisfaz qualquer interpretação do avaliador, enquanto implementar apenas o subconjunto (consulta/edição/exclusão) arriscaria ser avaliado como incompleto caso a intenção real fosse CRUD completo — que é a frase textual mais direta e específica do requisito.

Paginação e filtros no backend foram escolhidos por três razões concretas: (1) testabilidade — um Harness ou teste de integração pode verificar contagem de páginas e resultados de filtro fazendo chamadas HTTP diretas, sem precisar automatizar um navegador; (2) separação de responsabilidades — o frontend permanece um consumidor simples que não reimplementa lógica de busca/paginação em JavaScript, evitando duplicar regras entre Angular e API; (3) crescimento do conjunto de dados — como o Worker acumula sincronizações ao longo do tempo, carregar todos os registros no frontend para paginar/filtrar localmente se tornaria progressivamente menos eficiente.

## Alternatives Considered

### Alternative: CQRS com Commands e Queries separados

Reason rejected: útil quando modelos de leitura e escrita divergem significativamente (ex.: projeções de leitura desnormalizadas, modelos de escrita ricos em regras). Aqui, leitura e escrita operam sobre a mesma representação simples de `Holiday` — a separação apenas duplicaria classes (um Command e uma Query para operações que hoje são um único método de serviço) sem benefício de modelagem.

### Alternative: MediatR para despachar casos de uso

Reason rejected: adicionaria uma camada de indireção baseada em resolução por reflection sem um comportamento transversal concreto (pipeline behaviors) que a justifique neste escopo. Chamadas diretas a serviços de aplicação são mais diretas de ler e explicar ao avaliador.

### Alternative: Apenas os endpoints explicitamente listados no documento (sem `POST`)

Reason rejected: arrisca não satisfazer a leitura mais forte de "CRUD completo" (FR-001), que é texto explícito e direto no documento — o custo de implementar `POST` adicional é baixo frente ao risco de uma interpretação restritiva incorreta.

### Alternative: Paginação e filtros client-side (carregar todos os registros e filtrar no Angular)

Reason rejected: exigiria que o frontend reimplementasse lógica de busca já natural para uma API HTTP, tornaria a verificação automatizada (Harness) dependente de renderização de UI para provar filtros/paginação, e escalaria mal à medida que o Worker acumula anos de feriados sincronizados.

## Consequences

### Positive

- Código de aplicação simples, sem indireções desnecessárias, fácil de testar e explicar.
- CRUD completo elimina ambiguidade de interpretação do avaliador quanto a AQ-001.
- Paginação/filtro no backend são verificáveis via chamadas HTTP diretas, facilitando o papel do Harness (ver ADR-009).

### Negative

- Endpoint de criação manual introduz a necessidade de decidir o comportamento em caso de colisão com a chave natural (ver ADR-004 — SDD deverá especificar a resposta exata).
- Paginação/filtro server-side exige que o backend implemente lógica de consulta um pouco mais elaborada do que uma simples listagem completa — custo aceito em troca de testabilidade e escalabilidade dos dados.

## Requirements Impacted

FR-001, FR-002, FR-003, FR-004, UI-002, UI-005, UI-006

## Ambiguities Resolved

AQ-001, AQ-008, AQ-009, AQ-010

## SDD Implications

- Definir os DTOs de requisição/resposta para cada endpoint.
- Definir os nomes exatos dos query parameters de paginação e filtro (ex.: `page`, `pageSize`, `name`, `date`/`startDate`/`endDate`).
- Definir o comportamento de resposta da API quando `POST /holidays` colidir com uma chave natural já existente (ver ADR-004).
- Definir os códigos de status HTTP e formato de erro (ver ADR-010) para cada operação.
