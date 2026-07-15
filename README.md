# HolidayHub

HolidayHub é uma solução Full Stack para sincronizar feriados nacionais, armazená-los em SQLite e disponibilizar consulta, edição, exclusão, filtros e paginação. Um Worker executa a sincronização periodicamente, enquanto a API HTTP e a aplicação Angular oferecem as interfaces de integração e manutenção.

## Funcionalidades

- API com criação, consulta, edição e exclusão de feriados.
- Consulta paginada com filtros server-side por nome e data.
- Problem Details global, documentação Swagger/OpenAPI e Health Check do SQLite.
- Worker com execução imediata e periódica, sincronização idempotente, transação do lote, resiliência HTTP e logs estruturados.
- Proteção contra sobrescrita automática de registros editados manualmente.
- Frontend com grid de cinco registros por página, filtros, edição, confirmação de exclusão e estados de loading, vazio e erro.

A criação está disponível na API, mas não faz parte do fluxo implementado no frontend.

## Arquitetura

A solução aplica Clean Architecture pragmática, Clean Code, SOLID e DDD pragmático. As regras de domínio permanecem no Domain; a Application define casos de uso e portas; a Infrastructure implementa persistência e integração externa; API e Worker são composition roots. O desenvolvimento foi orientado por TDD, ADRs, SDDs e um Harness black-box.

A direção principal das dependências internas é:

```text
Domain <- Application <- Infrastructure <- API / Worker
```

O frontend consome somente o contrato HTTP. Não são usados MediatR, CQRS, Generic Repository, NgRx ou microservices.

## Tecnologias

- .NET 8 e ASP.NET Core 8
- Worker Service / `BackgroundService`
- Entity Framework Core 8.0.18 e SQLite
- Angular Core 21.2.18 e Angular Material 21.2.14
- RxJS 7.8.2 e Vitest 4.1.10
- PowerShell para o Harness

## Estrutura do repositório

```text
src/HolidayHub.Domain          Entidade e invariantes do domínio
src/HolidayHub.Application     Casos de uso, portas e contratos
src/HolidayHub.Infrastructure  EF Core, SQLite e integração externa
src/HolidayHub.Api             API HTTP e composition root
src/HolidayHub.Worker          Sincronização periódica
tests/                         Testes backend por camada
frontend/holiday-hub-web       Aplicação Angular standalone
harness/                       Verificação black-box HC-001 a HC-019
docs/                          Requirements, ADRs, SDDs e TASKs
```

## Pré-requisitos

- .NET SDK 8
- Node.js compatível com Angular 21: `^20.19.0`, `^22.12.0` ou `>=24.0.0`
- npm compatível com Angular CLI 21 (o workspace registra npm 11.11.0)
- Windows PowerShell para executar o Harness conforme documentado

SQL Server não é necessário. Docker é opcional: a seção [Executando com Docker](#executando-com-docker) cobre a alternativa em container.

## Configuração

Os hosts usam a configuração padrão do .NET e aceitam overrides por variáveis de ambiente.

### API

```json
{
  "ConnectionStrings": {
    "HolidayHubDatabase": "Data Source=holidayhub.db"
  }
}
```

### Worker

| Chave | Padrão | Finalidade |
|---|---:|---|
| `ConnectionStrings:HolidayHubDatabase` | `Data Source=holidayhub.db` | Banco SQLite |
| `Worker:SyncIntervalHours` | `24` | Intervalo entre ciclos |
| `Worker:ExternalApi:BaseUrl` | `http://dadosbr.github.io/feriados/nacionais.json` | Fonte externa |
| `Worker:ExternalApi:TimeoutSeconds` | `10` | Timeout HTTP |
| `Worker:ExternalApi:MaxRetryAttempts` | `3` | Tentativas de retry |
| `Worker:ExternalApi:RetryBackoffSeconds` | `2` | Backoff inicial em segundos |

API e Worker são processos independentes. Para compartilharem dados, configure ambos com a mesma connection string e o mesmo arquivo SQLite. Não armazene secrets nem paths absolutos específicos da máquina no repositório.

## Banco de dados e migrations

O projeto possui uma migration inicial em `src/HolidayHub.Infrastructure/Persistence/Migrations`. API e Worker executam `MigrateAsync` antes de ficarem prontos, portanto a aplicação manual da migration não é obrigatória para a execução normal.

O schema possui índice único para a chave natural `Date + Name`. Arquivos locais `*.db`, `*.sqlite` e `*.sqlite3` são artefatos de execução e não devem ser versionados. Os testes de persistência usam SQLite real, não EF Core InMemory.

## Executando a API

Na raiz do repositório:

```powershell
dotnet restore HolidayHub.sln
dotnet run --project src/HolidayHub.Api/HolidayHub.Api.csproj
```

O perfil `http` define `http://localhost:5253`; o perfil `https` também define `https://localhost:7255`. Confirme sempre as URLs efetivamente impressas pelo host. Em `Development`, a UI do Swagger fica em `/swagger`; o Health Check fica em `/health`.

Exemplos com o perfil HTTP:

- Swagger: `http://localhost:5253/swagger`
- Health Check: `http://localhost:5253/health`

## Executando o Worker

Em outro terminal, na raiz do repositório:

```powershell
dotnet run --project src/HolidayHub.Worker/HolidayHub.Worker.csproj
```

O Worker aplica migrations, executa um ciclo imediatamente no startup e aguarda o intervalo configurado antes dos ciclos seguintes. O `syncYear` é obtido no início de cada ciclo. Encerre com `Ctrl+C`.

## Executando o frontend

```powershell
cd frontend/holiday-hub-web
npm install
npm start
```

O servidor Angular informa sua URL no terminal; a rota funcional é `/holidays`. Para build e testes:

```powershell
npm.cmd run build
npm.cmd test -- --watch=false
```

O `HolidayApiService` usa a rota relativa `/api/holidays`. O workspace atual não configura proxy de desenvolvimento e a API não configura CORS. Assim, `npm start` e a API em origens diferentes não formam, sozinhos, uma integração local funcional: para consumo integrado é necessário hospedar frontend e API sob a mesma origem ou fornecer externamente um reverse proxy que encaminhe `/api` para a API. O cenário Docker abaixo fornece esse reverse proxy.

## Executando com Docker

Pré-requisito: Docker com suporte a Compose (`docker compose` ou `docker-compose`).

Na raiz do repositório:

```powershell
docker compose up --build
```

São iniciados três serviços:

| Serviço | Descrição | Porta local |
|---|---|---|
| `api` | API HolidayHub | `http://localhost:8080` (Swagger em `/swagger`, Health em `/health`) |
| `worker` | Worker de sincronização, aguarda a API ficar saudável antes de iniciar | sem porta exposta |
| `frontend` | Build de produção do Angular servido por Nginx, com proxy reverso de `/api` e `/health` para o serviço `api` | `http://localhost:4200` |

`api` e `worker` compartilham o mesmo arquivo SQLite através do volume nomeado `holidayhub-data` (montado em `/data` nos dois containers), resolvendo a exigência de connection string idêntica descrita em [Configuração](#configuração). O `frontend` resolve o gap de mesma origem citado acima: o Nginx serve os arquivos estáticos e encaminha `/api/*` e `/health` para `api:8080`, então o `HolidayApiService` funciona sem alterações e sem CORS.

Para parar e remover os containers:

```powershell
docker compose down
```

Para também remover o volume com os dados do SQLite:

```powershell
docker compose down -v
```

Os Dockerfiles ficam em `src/HolidayHub.Api/Dockerfile`, `src/HolidayHub.Worker/Dockerfile` e `frontend/holiday-hub-web/Dockerfile`; a orquestração está em `docker-compose.yml` na raiz.

## Endpoints

| Método | Rota | Comportamento |
|---|---|---|
| `POST` | `/api/holidays` | Cria um feriado |
| `GET` | `/api/holidays` | Consulta paginada e filtrada |
| `GET` | `/api/holidays/{id}` | Consulta por ID |
| `PUT` | `/api/holidays/{id}` | Atualiza manualmente |
| `DELETE` | `/api/holidays/{id}` | Exclui fisicamente |
| `GET` | `/health` | Verifica a saúde da API e do SQLite |

`GET /api/holidays` aceita `page`, `pageSize`, `name` e `date`. O documento OpenAPI completo é disponibilizado em `/swagger` no ambiente `Development`.

## Contrato de data

Feriados representam datas civis: o backend usa `DateOnly`, o contrato HTTP usa string `yyyy-MM-dd` e o frontend preserva essa string sem conversão de timezone. Não há semântica de hora, UTC ou timestamp.

## Testes

Backend, a partir da raiz:

```powershell
dotnet build HolidayHub.sln --no-restore
dotnet test HolidayHub.sln --no-build
```

Frontend, dentro de `frontend/holiday-hub-web`:

```powershell
npm.cmd run build
npm.cmd test -- --watch=false
```

As quantidades de testes podem evoluir; o critério é exit code de sucesso e nenhuma falha.

## Harness

O Harness complementa os testes automatizados executando HC-001 a HC-019 contra processos reais da API e do Worker, HTTP real, fake externo controlado e SQLite temporário isolado:

```powershell
powershell -ExecutionPolicy Bypass -File .\harness\run-harness.ps1
```

Ele imprime PASS/FAIL por check, remove processos e artefatos temporários e retorna `0` somente quando todos os checks obrigatórios passam. Consulte o [guia detalhado do Harness](harness/README.md).

## Decisões arquiteturais

- SQLite com migrations e índice único `Date + Name`.
- Sincronização idempotente; edições com `IsManuallyModified` têm precedência.
- Datas civis representadas por `DateOnly` e `yyyy-MM-dd`.
- Worker baseado em `BackgroundService` com transação por ciclo.
- Angular standalone com Signals locais e sem NgRx.
- Harness black-box separado das suítes automatizadas.

As justificativas completas estão nos [ADRs](docs/adr/README.md) e [SDDs](docs/sdd/README.md).

## Observações conhecidas

- Atualizar um Holiday para uma combinação `Date + Name` já existente não possui contrato HTTP explícito. A constraint única do SQLite pode gerar `DbUpdateException`, tratada atualmente como HTTP 500. É uma limitação conhecida, não o comportamento desejado de conflito.
- O build de produção do frontend é aprovado, mas o initial bundle observado é aproximadamente 666.82 kB para um budget de warning de 500 kB.
- A integração local frontend/API (fora do Docker) possui o gap de mesma origem descrito em “Executando o frontend”: não há proxy Angular nem CORS configurado. O cenário [Docker](#executando-com-docker) resolve isso via reverse proxy Nginx.

## Documentação adicional

- [Requirements](docs/REQUIREMENTS.md)
- [Matriz de rastreabilidade](docs/TRACEABILITY.md)
- [Checklist do desafio](docs/TEST-CHALLENGE-CHECKLIST.md)
- [Architecture Decision Records](docs/adr/README.md)
- [Software Design Documents](docs/sdd/README.md)
- [Plano e status das TASKs](docs/tasks/README.md)
- [Harness](harness/README.md)
