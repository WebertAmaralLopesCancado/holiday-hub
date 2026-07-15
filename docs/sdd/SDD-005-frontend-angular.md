# SDD-005 — Frontend Angular

## Status

Approved for Task Decomposition

## Purpose

Especificar a tela de gerenciamento de feriados no Angular: grid paginado, filtros, edição, exclusão com confirmação, e os estados de loading/vazio/erro, consumindo os contratos definidos em SDD-004.

## Requirements

UI-001, UI-002, UI-003, UI-004, UI-005, UI-006, NFR-005, INT-003

## Architecture Decisions

ADR-007 (Date Representation — formato de exibição), ADR-008 (Frontend Architecture)

## Scope

- Tela principal de listagem de feriados (grid, paginação, filtros).
- Edição de um feriado existente (formulário em diálogo).
- Exclusão de um feriado com confirmação.
- Estados de loading, vazio e erro.
- Serviço HTTP de consumo da API (SDD-004).

## Out of Scope

- **Criação de um novo feriado pela interface.** Nenhum Requirement de Frontend (UI-001 a UI-006) solicita um formulário ou botão de criação — o documento fonte pede apenas exibição, edição, exclusão e filtros. O endpoint `POST /api/holidays` (SDD-004) permanece disponível para consumidores diretos (ex.: Swagger/Postman), mas não é exposto nesta tela. Caso um requisito de criação pela UI seja identificado futuramente, isso exigirá uma nova especificação, não uma extensão silenciosa desta.
- Autenticação/autorização (não solicitada por nenhum requisito).
- Contratos HTTP em si (SDD-004) — este documento apenas consome os contratos já definidos.
- Implementação do backend/API (SDD-001 a SDD-004).

## Design

### Tela principal (`HolidayListComponent`)

Rota única de feature (`/holidays`), composta por:

- **Barra de filtros**: campo de texto para nome (UI-005) e um seletor de data (UI-006). Alterar qualquer filtro reseta a página para 1 e dispara uma nova consulta ao backend (paginação/filtro são server-side, ADR-006/SDD-004).
- **Grid** (`MatTable`): colunas Data, Nome, Tipo, e uma coluna de ações com ícone de edição (UI-003) e ícone de exclusão (UI-004).
- **Paginação** (`MatPaginator`): fixada em 5 itens por página (UI-002); a navegação entre páginas dispara uma nova consulta ao backend com o `page` correspondente.
- **Loading**: indicador visível enquanto uma requisição (listagem, edição ou exclusão) está em andamento.
- **Empty state**: mensagem explícita quando a página atual não contém registros (tabela vazia ou filtro sem correspondência) — não é exibido um grid em branco (AQ-013).
- **Erro**: mensagem visível quando uma requisição falha; o conteúdo anteriormente carregado no grid não é descartado por uma falha de uma ação isolada (ex.: falha ao excluir não limpa a listagem).

### Edição (`HolidayEditDialogComponent`)

Aberto ao clicar no ícone de edição de uma linha. Formulário com Nome, Data, Descrição, Legislação, Tipo, pré-preenchido com os valores atuais. Ao salvar, chama `PUT /api/holidays/{id}` (SDD-004); em sucesso, fecha o diálogo e atualiza a linha correspondente no grid; em falha de validação, exibe o erro no próprio formulário.

### Exclusão (confirmação obrigatória — resolve AQ-012)

Ao clicar no ícone de exclusão, um diálogo de confirmação (`ConfirmDialogComponent`, reutilizável) é exibido. Somente ao confirmar, `DELETE /api/holidays/{id}` (SDD-004) é chamado; ao cancelar, nenhuma requisição é enviada e a linha permanece inalterada.

### Serviço HTTP (`HolidayApiService`)

Encapsula `HttpClient`, expondo apenas os métodos necessários ao escopo desta tela: obter página filtrada, editar, excluir. Não expõe um método de criação (ver Out of Scope).

### Estado (Angular Signals)

Estado local ao componente de listagem, sem store global (ADR-008): página atual, filtro de nome, filtro de data, lista de itens da página atual, contagem total, flag de carregamento, mensagem de erro atual. O limite de HTTP (`HttpClient.get`, que retorna `Observable`) é convertido para Signal no ponto de consumo (`toSignal` ou equivalente).

### Formato de data

Internamente (requisições/respostas HTTP), a data trafega como string ISO `yyyy-MM-dd` (ADR-007). Na exibição ao usuário (grid, formulário de edição, seletor de filtro), a data é apresentada no formato `dd/MM/yyyy` (convenção brasileira), convertida apenas na camada de apresentação — nunca alterando o valor transmitido à API.

## Components

- `HolidayListComponent` (standalone) — página principal.
- `HolidayEditDialogComponent` (standalone, Angular Material Dialog) — formulário de edição.
- `ConfirmDialogComponent` (standalone, Angular Material Dialog, reutilizável) — confirmação de exclusão.
- `HolidayApiService` — cliente HTTP tipado para os contratos de SDD-004.

## Data and Contracts

### Modelo de item exibido no grid (equivalente a `HolidayResponse` de SDD-004)

| Field | Type | Notes |
|-------|------|-------|
| `id` | `number` | |
| `date` | `string` (ISO `yyyy-MM-dd`) | Exibido como `dd/MM/yyyy`. |
| `name` | `string` | |
| `description` | `string \| null` | |
| `legislation` | `string \| null` | |
| `type` | `string \| null` | |
| `isManuallyModified` | `boolean` | Não exibido na UI nesta especificação (informação interna); pode ser usado futuramente para um indicador visual — fora de escopo aqui por não ser exigido por nenhum Requirement. |

### Parâmetros de consulta enviados pelo `HolidayApiService`

| Param | Type | Notes |
|-------|------|-------|
| `page` | `number` | Página atual, base 1. |
| `pageSize` | `number` | Sempre `5` (UI-002). |
| `name` | `string \| undefined` | Enviado somente quando o filtro de nome não está vazio. |
| `date` | `string \| undefined` (ISO `yyyy-MM-dd`) | Enviado somente quando o filtro de data está preenchido. |

## Business Rules

- **BR-001**: O grid sempre solicita `pageSize=5` ao backend (UI-002).
- **BR-002**: Alterar o filtro de nome ou de data reseta a paginação para a página 1.
- **BR-003**: A exclusão exige confirmação explícita do usuário antes do envio da requisição `DELETE` (AQ-012).
- **BR-004**: O grid exibe uma mensagem de estado vazio explícita quando a página atual não contém registros, independentemente da causa (ausência total de dados ou filtro sem correspondência) (AQ-013).
- **BR-005**: Um indicador de carregamento é exibido durante qualquer requisição em andamento (listagem, edição, exclusão); o botão de confirmação da ação em andamento é desabilitado durante esse período para evitar envio duplicado.
- **BR-006**: Em caso de falha de uma requisição, uma mensagem de erro é exibida ao usuário; uma falha em uma ação isolada (editar/excluir) não descarta o conteúdo já carregado no grid.
- **BR-007**: Datas são exibidas ao usuário no formato `dd/MM/yyyy`; o valor transmitido à API permanece `yyyy-MM-dd` (ADR-007).
- **BR-008**: Não existe formulário ou botão de criação de novo feriado nesta especificação (ver Out of Scope).

## Error Scenarios

| Scenario | Expected Behavior |
|----------|--------------------|
| Requisição de listagem falha (erro de rede/servidor) | Mensagem de erro exibida; grid mantém o último estado válido carregado, se houver. |
| Requisição de edição falha por validação (400) | Erro exibido dentro do próprio formulário do diálogo; diálogo permanece aberto para correção. |
| Requisição de edição falha por recurso não encontrado (404) | Diálogo fecha com mensagem de erro; grid é recarregado para refletir o estado real do backend. |
| Requisição de exclusão falha | Mensagem de erro exibida; linha permanece no grid (não é removida otimisticamente antes da confirmação do backend). |
| Página atual/filtro não retorna registros | Estado vazio explícito (BR-004), não é tratado como erro. |

## Acceptance Criteria

- **AC-001**: Dado que a página atual do backend retorna 5 registros, quando o grid renderiza, então exatamente 5 linhas são exibidas.
- **AC-002**: Dado que o usuário digita um filtro de nome, quando o valor muda, então uma nova requisição é enviada com `page=1` e o novo filtro de nome.
- **AC-003**: Dado que o usuário clica no ícone de exclusão e cancela o diálogo de confirmação, quando o cancelamento ocorre, então nenhuma requisição `DELETE` é enviada e a linha permanece no grid.
- **AC-004**: Dado que o usuário clica no ícone de exclusão e confirma, quando a confirmação ocorre, então uma requisição `DELETE` é enviada e, em sucesso, a linha é removida do grid.
- **AC-005**: Dado que o backend retorna `items: []` para os filtros atuais, quando a resposta é renderizada, então uma mensagem de estado vazio é exibida em vez de um grid em branco.
- **AC-006**: Dado que uma requisição de listagem está em andamento, quando o componente renderiza, então um indicador de carregamento é visível.
- **AC-007**: Dado que a requisição de listagem falha, quando o erro é capturado, então uma mensagem de erro é exibida ao usuário.
- **AC-008**: Dado que o usuário edita um feriado com dados válidos, quando a requisição `PUT` é bem-sucedida, então o diálogo fecha e o grid reflete os novos valores.
- **AC-009**: Dado um feriado com `date="2026-12-25"`, quando exibido no grid, então o valor apresentado é `25/12/2026`.

## TDD Expectations

Testes deverão ser escritos antes da implementação para:

- `HolidayApiService`: construção correta dos query parameters (page, pageSize, name, date) e mapeamento da resposta.
- `HolidayListComponent`: comportamento de reset de paginação ao alterar filtros (AC-002); exibição de estado vazio (AC-005); exibição de loading (AC-006); exibição de erro sem descartar dados válidos (AC-007).
- `ConfirmDialogComponent`/fluxo de exclusão: nenhuma chamada `DELETE` sem confirmação (AC-003); chamada correta após confirmação (AC-004).
- `HolidayEditDialogComponent`: submissão bem-sucedida atualiza o grid (AC-008); formatação de data na exibição (AC-009).

Mocks de `HttpClient`/`HolidayApiService` são usados nesses testes — nenhuma chamada de rede real.

## Harness Evidence

- **HC-015**: Provar que o build de produção do frontend (`ng build` ou equivalente) é concluído com sucesso.
- **HC-016**: Provar que a suíte de testes automatizados do frontend, quando existente, é executada e conclui sem falhas.

## Dependencies

- Depende de: SDD-004 (contratos HTTP consumidos).
- Não é dependência de nenhum outro SDD (é a camada mais externa do sistema).
