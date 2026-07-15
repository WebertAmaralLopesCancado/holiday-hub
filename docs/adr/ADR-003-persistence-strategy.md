# ADR-003 — Persistence Strategy

## Status

Accepted

## Date

2026-07-15

## Context

O teste exige uma tabela persistente com os mesmos atributos retornados pela API externa (DATA-001), persistência automática dos dados sincronizados (DATA-002), e a entrega de "script de criação do banco de dados ou migrations" (DEL-002). É necessário decidir o motor de banco de dados, o ORM, a estratégia de migrations e a forma de acesso a dados a partir de Application (repositório específico vs. genérico vs. acesso direto ao `DbContext`).

## Decision

- **EF Core** é o ORM adotado.
- **SQLite** é o banco de dados principal (arquivo local), usado tanto em desenvolvimento quanto como padrão de execução para o avaliador.
- **EF Core Migrations** é o mecanismo escolhido para satisfazer DEL-002 (script de criação do banco), em vez de scripts SQL manuais.
- Toda a responsabilidade de persistência (DbContext, mapeamentos Fluent API, migrations, implementação de repositórios) pertence exclusivamente a `HolidayHub.Infrastructure`. Nem Domain nem Application referenciam EF Core.
- Application define uma interface específica `IHolidayRepository` (não genérica) com os métodos necessários ao domínio (ex.: obter por identidade técnica, obter por chave natural, listar paginado/filtrado, adicionar, atualizar, remover). Infrastructure implementa essa interface usando o `DbContext`.
- **Generic Repository (`IRepository<T>`) é rejeitado.**
- **EF Core InMemory provider é rejeitado como motor de persistência**, inclusive para testes de Infrastructure/API (ver também ADR-009), pois não é a mesma decisão que "usar SQLite em memória para testes" — a rejeição aqui é especificamente do provider `Microsoft.EntityFrameworkCore.InMemory`.

## Rationale

SQLite foi escolhido porque é a opção que maximiza "clareza para o avaliador" (regra #9): não exige instalar ou subir um servidor de banco de dados separado — o avaliador clona o repositório, executa a aplicação, e o banco de dados é criado automaticamente via migrations. Isso também satisfaz DATA-001/DATA-002 de forma direta, já que é um banco de dados relacional real e persistente entre execuções (diferente do provider InMemory, que perde os dados ao final do processo e não representa uma "tabela no banco de dados" no sentido exigido).

EF Core Migrations foi preferido a scripts SQL manuais porque gera o histórico de schema automaticamente a partir do modelo de domínio, reduz risco de divergência entre modelo e schema, e é a prática convencional em projetos .NET avaliados por "Modelagem do banco de dados" (EVAL-005) — sem que isso impeça também disponibilizar o script SQL gerado como artefato de entrega, se conveniente na etapa de implementação.

Repositório específico (não genérico) foi escolhido porque, com uma única entidade e um conjunto pequeno e conhecido de operações (CRUD + paginação/filtro + busca por chave natural), um repositório genérico não elimina duplicação real — não há um segundo agregado para justificar reuso genérico — e tende a vazar `IQueryable` para fora de Infrastructure ou a exigir Specification Pattern para suportar os filtros de UI-005/UI-006, adicionando indireção sem necessidade. Uma interface especifica também é mais fácil de simular (fake/mock) em testes de Application, favorecendo testabilidade (regra #9) de forma mais direta do que um repositório genérico.

## Alternatives Considered

### Alternative: EF Core InMemory provider como banco principal

Reason rejected: dados não persistem entre execuções do processo, o que contradiz diretamente DATA-001 ("tabela no banco de dados") e DEL-002 (script/migrations pressupõe um schema real). Também não valida constraints reais (ex.: unicidade de chave natural, ver ADR-004), podendo mascarar bugs de deduplicação que só apareceriam em um banco relacional real.

### Alternative: SQL Server / PostgreSQL como banco principal

Reason rejected: exigem infraestrutura adicional (servidor local, container, string de conexão específica) para o avaliador rodar o projeto — custo desproporcional ao propósito do teste técnico, que é avaliar arquitetura e código, não operação de infraestrutura. SQLite é suficiente para demonstrar modelagem de dados e migrations com o mesmo rigor.

### Alternative: Repository genérico (`IRepository<T>`) com métodos como `GetAll()`, `Add(T)`, `Update(T)`

Reason rejected: não resolve um problema concreto neste domínio de entidade única; tende a expor `IQueryable<T>` fora de Infrastructure (vazando detalhes do EF Core para Application) ou a exigir Specification Pattern para os filtros exigidos por UI-005/UI-006, o que é indireção sem benefício real aqui.

### Alternative: Application acessando `DbContext` diretamente, sem interface de repositório

Reason rejected: acoplaria Application diretamente ao EF Core, violando Dependency Inversion e dificultando testar os casos de uso sem um banco de dados real (ou o InMemory provider, já rejeitado). A interface de repositório é o único ponto de indireção necessário para permitir testes de Application com fakes/mocks simples.

## Consequences

### Positive

- Execução do projeto pelo avaliador não depende de infraestrutura externa.
- Migrations documentam e versionam o schema automaticamente, atendendo DEL-002 e EVAL-005.
- Repositório específico mantém a API de acesso a dados pequena, legível e alinhada exatamente às necessidades de FR-001..004 e UI-005/006.

### Negative

- SQLite tem limitações de concorrência de escrita em comparação a um SGBD cliente-servidor — aceitável dado o volume de dados (feriados nacionais) e o escopo de um teste técnico, não de um sistema de produção de alta concorrência.
- Repositório específico (não genérico) exige adicionar métodos explicitamente caso novas necessidades de consulta surjam — trade-off aceito em favor de uma interface mais clara e testável.

## Requirements Impacted

DATA-001, DATA-002, DEL-002, NFR-004

## Ambiguities Resolved

None.

## SDD Implications

- Definir o schema exato da tabela (colunas, tipos, índices) incluindo o índice de unicidade da chave natural definida em ADR-004.
- Definir a assinatura completa de `IHolidayRepository`.
- Definir a estratégia de nomenclatura e local do arquivo de banco SQLite (ex.: caminho relativo, connection string via configuração).
