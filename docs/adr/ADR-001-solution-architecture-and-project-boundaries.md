# ADR-001 — Solution Architecture and Project Boundaries

## Status

Accepted

## Date

2026-07-15

## Context

O HolidayHub precisa de dois pontos de entrada independentes que operam sobre o mesmo domínio e os mesmos dados: uma API HTTP para CRUD (FR-001..FR-004) e um Worker/Background Service para sincronização periódica (FR-005, INT-002). Ambos precisam compartilhar as mesmas regras de negócio e a mesma camada de persistência sem duplicação (NFR-007), e o teste avalia explicitamente "Organização da solução" (EVAL-001) e "Arquitetura da aplicação" (EVAL-004).

O prompt sugere uma estrutura de referência:

```
src/
├── HolidayHub.Domain
├── HolidayHub.Application
├── HolidayHub.Infrastructure
├── HolidayHub.Api
└── HolidayHub.Worker

frontend/
└── holiday-hub-web

tests/
├── HolidayHub.Domain.Tests
├── HolidayHub.Application.Tests
├── HolidayHub.Infrastructure.Tests
└── HolidayHub.Api.Tests
```

Esta estrutura precisa ser avaliada quanto à proporcionalidade — não deve ser aceita apenas por ser um padrão conhecido.

## Decision

A estrutura proposta é adotada, com os seguintes papéis e direção de dependência explícitos:

- **HolidayHub.Domain** — entidade `Holiday`, regras/invariantes intrínsecas ao feriado. Zero dependências externas (nem de Infrastructure, nem de frameworks).
- **HolidayHub.Application** — casos de uso (serviços de aplicação), portas/abstrações de persistência (`IHolidayRepository`) e de integração externa (`IExternalHolidayApiClient`). Depende apenas de Domain.
- **HolidayHub.Infrastructure** — implementação do EF Core (DbContext, mapeamentos, migrations), implementação dos repositórios e do cliente HTTP externo. Depende de Application (implementa as portas) e de Domain.
- **HolidayHub.Api** — camada de apresentação HTTP (controllers/minimal APIs), composição/DI. Depende de Application e Infrastructure (apenas para registro de DI na composition root).
- **HolidayHub.Worker** — processo hospedado (`BackgroundService`) que invoca os mesmos casos de uso de sincronização definidos em Application. Depende de Application e Infrastructure (mesma composition root pattern que a API).
- **frontend/holiday-hub-web** — aplicação Angular, projeto separado, consumindo somente a API HTTP (INT-003), sem acesso direto a banco de dados ou à API externa.
- **tests/** — um projeto de teste por camada de produção, espelhando a estrutura de produção.

Api e Worker são dois processos de entrada distintos que compartilham Domain + Application + Infrastructure — não há duplicação de regra de negócio entre eles.

## Rationale

Essa estrutura é o mínimo necessário para satisfazer um requisito concreto e explícito: dois processos independentes (API e Worker) precisam operar sobre as mesmas regras e os mesmos dados (NFR-007). Sem uma camada Application compartilhada, a lógica de upsert/deduplicação teria que ser duplicada entre API e Worker, o que violaria diretamente a consistência exigida. A separação Domain/Application também é o que permite testar regras de negócio sem infraestrutura real (testabilidade, regra de decisão #9), e a inversão de dependência (Infrastructure implementando portas definidas em Application) é o que possibilita trocar SQLite por outro provedor sem tocar em regra de negócio.

Não se trata de arquitetura por currículo: cada projeto existe porque resolve um problema concreto de compartilhamento de lógica entre dois processos, e não porque "Clean Architecture" é uma prática valorizada em abstrato.

## Alternatives Considered

### Alternative: Solução única em um projeto ASP.NET Core (Api + Worker no mesmo processo, sem camadas)

Um único projeto contendo controllers, `BackgroundService` e acesso a dados diretamente via EF Core, sem separação de camadas.

Reason rejected: dificultaria testar regras de negócio isoladamente de EF Core/HTTP, e não demonstraria separação de responsabilidades — um critério de avaliação explícito (EVAL-004, NFR-003). Também tornaria mais fácil duplicar regras de sincronização entre a rota de API e o loop do Worker, pois não haveria um único lugar (Application) para essa lógica residir.

### Alternative: Arquitetura de microserviços (API e Worker como serviços independentes com bancos de dados próprios, comunicação assíncrona via fila/mensageria)

Reason rejected: explicitamente fora de escopo pela regra de decisão #7 ("Não transformar este teste em arquitetura de microserviços"). O domínio é um único agregado simples; introduzir mensageria, múltiplos bancos de dados ou contratos de integração assíncrona entre serviços resolveria um problema de escala que não existe neste teste técnico, e aumentaria drasticamente o esforço de configuração sem benefício avaliável.

### Alternative: Domain e Application fundidos em um único projeto

Reason rejected: embora tecnicamente viável para um domínio tão pequeno, a divisão foi mantida porque Domain (zero dependências) e Application (define portas de persistência/integração) têm motivos de existência distintos e testáveis separadamente; a divisão não introduz overhead de configuração relevante (são dois projetos de classe simples) e mantém a direção de dependência explícita, o que facilita a leitura da arquitetura pelo avaliador.

## Consequences

### Positive

- API e Worker reutilizam exatamente a mesma lógica de sincronização/CRUD, eliminando risco de divergência de comportamento.
- Regras de negócio podem ser testadas sem banco de dados real ou servidor HTTP.
- A estrutura comunica claramente a arquitetura ao avaliador, atendendo EVAL-001 e EVAL-004.
- Trocar o provedor de banco de dados (ex.: SQLite → outro) não exige alterar Domain/Application.

### Negative

- Mais projetos para configurar inicialmente (overhead de setup) comparado a uma solução monolítica de um único projeto.
- Exige disciplina para não vazar dependências de Infrastructure em Application/Domain durante a implementação.

## Requirements Impacted

FR-001, FR-002, FR-003, FR-004, FR-005, INT-003, NFR-002, NFR-003, NFR-007

## Ambiguities Resolved

None.

## SDD Implications

- Definir os namespaces e convenções de nomenclatura de classes dentro de cada projeto.
- Definir o mecanismo de composição/DI (Program.cs de Api e de Worker) e como ambos registram os mesmos serviços de Infrastructure/Application.
- Definir a estrutura de pastas dentro de cada projeto (ex.: `Application/UseCases`, `Infrastructure/Persistence`).
