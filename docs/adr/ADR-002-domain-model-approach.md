# ADR-002 — Domain Model Approach

## Status

Accepted

## Date

2026-07-15

## Context

O domínio do HolidayHub é composto por uma única entidade de negócio (Feriado) com poucos atributos e sem relacionamentos com outras entidades. É necessário decidir o quanto de DDD tático é proporcional a essa complexidade, evitando cerimônia (regra de decisão #4: "DDD deverá ser aplicado proporcionalmente à complexidade do domínio").

## Decision

- Existe uma única entidade de domínio: `Holiday`, representando um feriado nacional.
- A identidade de negócio (natural key) e a identidade técnica são tratadas em **ADR-004** (não duplicadas aqui).
- Os únicos invariantes que pertencem ao Domain são: nome não vazio/obrigatório e data obrigatória (um `Holiday` não existe sem nome e sem data). Qualquer outra validação (formato de payload externo, duplicidade contra o banco, regras de sincronização) pertence à Application/Infrastructure, não ao Domain.
- **Value Objects são rejeitados** para este domínio: não há um tipo `HolidayName` ou `HolidayDate` dedicado. O tipo primitivo `string` (para nome) e `DateOnly` (para data, ver ADR-007) já expressam o conceito com clareza suficiente; não existe um invariante composto ou uma regra reutilizável entre múltiplos atributos que justifique encapsulá-los em um VO.
- `Holiday` é seu próprio limite de agregado (Aggregate Root em sentido degenerado): não possui entidades filhas nem coleções internas. Não é criada uma classe base `AggregateRoot` ou infraestrutura de agregação — o conceito existe apenas porque cada `Holiday` é uma unidade de consistência e persistência independente, não porque há necessidade de uma abstração formal.
- **Domain Events são rejeitados**: não há nenhum consumidor (dentro do escopo deste teste) que precise reagir a criação/edição/exclusão de um feriado além da própria persistência já realizada pela operação que originou a mudança. Introduzir eventos de domínio (e um dispatcher/mediador para publicá-los) resolveria um problema de desacoplamento entre múltiplos subscribers que não existe aqui.

## Rationale

O domínio é propositalmente simples: um registro com nome, data e (possivelmente) tipo/origem. Aplicar todo o repertório tático de DDD (Value Objects, Aggregate Root formal, Domain Events, Specifications) a uma única entidade sem invariantes complexos ou colaboradores é DDD cerimonial — o oposto do que a regra de decisão #4 pede. A decisão prioriza clareza para o avaliador (regra #9): uma classe `Holiday` legível, com poucas regras explícitas, comunica exatamente a complexidade real do problema.

## Alternatives Considered

### Alternative: Modelar `HolidayName` e `HolidayDate` como Value Objects

Descrição: encapsular nome e data em tipos imutáveis próprios com validação embutida.

Reason rejected: não há comportamento ou invariante adicional que um VO ofereceria além do que uma validação simples no construtor/setter da entidade já resolve. Adicionaria classes extras e conversões (para persistência e serialização HTTP) sem eliminar duplicação real de lógica.

### Alternative: Domain Events para notificar sincronização/alterações

Descrição: `Holiday` dispara um evento `HolidayCreated`/`HolidayUpdated` capturado por um `IDomainEventDispatcher` (ex.: via MediatR notifications).

Reason rejected: não existe um segundo efeito colateral (notificação, integração externa, auditoria separada) que dependa desses eventos neste teste técnico. Adicionar o mecanismo de despacho de eventos é infraestrutura sem consumidor — overengineering direto (regra de decisão #8).

### Alternative: Repository por agregado com Specification Pattern para consultas complexas

Descrição: usar um padrão de especificação (`ISpecification<Holiday>`) para compor filtros de forma reutilizável.

Reason rejected: os filtros exigidos (nome, data) são poucos e conhecidos antecipadamente (UI-005, UI-006); um método de repositório específico com parâmetros nomeados é mais simples e igualmente testável, sem a indireção de compor predicados dinamicamente.

## Consequences

### Positive

- Entidade `Holiday` extremamente legível e fácil de testar unitariamente.
- Nenhuma infraestrutura de eventos/mediação a manter ou explicar ao avaliador.
- Baixo custo de manutenção proporcional à real complexidade do domínio.

### Negative

- Caso o domínio cresça no futuro (múltiplos tipos de feriado com regras distintas, integrações adicionais), esta modelagem mínima precisaria ser revisitada — decisão aceita como proporcional ao escopo atual, não como arquitetura para crescimento hipotético.

## Requirements Impacted

FR-001, DATA-001

## Ambiguities Resolved

None.

## SDD Implications

- Definir os atributos exatos da entidade `Holiday` (nome dos campos, tipos, nulabilidade) com base no payload real de `nacionais.json`.
- Definir as mensagens de validação para os invariantes mínimos (nome/data obrigatórios).
