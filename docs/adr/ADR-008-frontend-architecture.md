# ADR-008 — Frontend Architecture

## Status

Accepted

## Date

2026-07-15

## Context

O documento indica preferência por Angular (UI-001) em versão estável e compatível com o cenário atual. É necessário decidir estilo de componentes, abordagem de estado reativo, uso de biblioteca de UI, e se uma solução de gerenciamento de estado global (NgRx) é necessária. Também é necessário resolver, no nível arquitetural, o comportamento esperado de confirmação de exclusão (**AQ-012**) e de estado vazio (**AQ-013**), deixando os detalhes visuais para o SDD.

## Decision

- **Angular** (versão estável mais recente disponível no momento da implementação) é o framework adotado, usando **standalone components** (sem NgModules).
- **Angular Signals** são usados para estado local de componente (dados do grid, filtros ativos, flags de loading/erro).
- **RxJS** continua sendo usado no limite natural do `HttpClient` do Angular (que retorna Observables); a integração entre esse limite e o estado do componente é feita via Signals (ex.: `toSignal`).
- **Angular Material** é adotado como biblioteca de UI, para grid/tabela, paginação, diálogo de confirmação e componentes de formulário.
- **NgRx é rejeitado.** Não há gerenciamento de estado global — o estado necessário (lista de feriados, página atual, filtros, loading/erro) é local à feature de Holidays e gerenciado por um serviço Angular simples (`HolidayApiService`) combinado a Signals no(s) componente(s).
- **Confirmação de exclusão (resolve AQ-012):** a exclusão de um registro exige uma etapa de confirmação explícita do usuário (ex.: diálogo modal) antes de ser efetivada. Essa confirmação é responsabilidade exclusiva do frontend — nenhum novo endpoint ou fluxo de exclusão em duas fases é criado no backend.
- **Estado vazio (resolve AQ-013):** o grid deve exibir uma mensagem explícita quando não houver registros a exibir, tanto na ausência total de dados quanto quando um filtro não retorna correspondências — o grid nunca deve ser deixado visualmente em branco sem explicação.
- **Loading e erro:** o frontend deve tratar explicitamente o estado de carregamento (indicador visível durante requisições) e o estado de erro (mensagem visível em caso de falha da API) — a existência desses estados é uma decisão arquitetural; sua aparência exata é responsabilidade do SDD.

## Rationale

Standalone components e Signals foram escolhidos por serem a abordagem idiomática atual do Angular para aplicações novas de porte pequeno/médio, reduzindo boilerplate (sem NgModules) e state management ad-hoc baseado em Subjects manuais — alinhado à regra de decisão #8 (evitar overengineering) e à simplicidade valorizada na regra #9.

Angular Material foi escolhido porque resolve concretamente grid com paginação e diálogo de confirmação — exatamente os componentes exigidos por UI-002/UI-003/UI-004 — sem exigir construir esses componentes do zero sob pressão de tempo de um teste técnico; isso também tende a produzir uma UI mais consistente e acessível para o avaliador.

NgRx foi avaliado e rejeitado porque existe para resolver problemas de estado compartilhado, complexo, entre múltiplas features não relacionadas, com necessidade de rastreabilidade de ações (time-travel debugging). O HolidayHub tem uma única feature (gestão de feriados) com estado essencialmente local a essa tela — introduzir actions/reducers/effects/selectors para isso é cerimônia sem problema concreto a resolver (violação direta das regras de decisão #2, #6 e #8).

Confirmação de exclusão foi decidida como obrigatória por ser uma prática de UX padrão para ações destrutivas e de baixíssimo custo de implementação com Angular Material (`MatDialog`), reduzindo risco de perda acidental de dados durante a demonstração/avaliação — e reforçando NFR-005 (funcionamento correto).

## Alternatives Considered

### Alternative: NgModules tradicionais em vez de standalone components

Reason rejected: standalone components é a direção atual recomendada pelo próprio Angular para novos projetos, reduzindo arquivos de configuração (módulos) sem nenhum ganho compensatório do modelo antigo para uma aplicação deste porte.

### Alternative: NgRx (ou outra store Redux-like) para estado do grid/filtros

Reason rejected: ver Rationale — não há estado compartilhado entre features desconexas nem necessidade de rastreamento de ações; um serviço simples + Signals resolve o mesmo problema com muito menos código e conceitos a explicar ao avaliador.

### Alternative: UI construída inteiramente com HTML/CSS customizado, sem biblioteca de componentes

Reason rejected: implicaria reconstruir grid paginado, diálogo de confirmação e inputs de filtro do zero, consumindo tempo de implementação sem benefício arquitetural — contraria a regra de decisão #9 (simplicidade e clareza) ao adicionar esforço não essencial.

### Alternative: Exclusão sem confirmação (ação imediata ao clicar no ícone de remoção)

Reason rejected: risco de perda de dados acidental durante a avaliação/demo, e diverge de práticas de UX padrão para ações destrutivas — o custo de adicionar uma confirmação é mínimo frente ao risco evitado.

## Consequences

### Positive

- Menos boilerplate e menos conceitos para o avaliador acompanhar (sem módulos, sem store global).
- Angular Material acelera a entrega de grid/paginação/diálogo com componentes testados e acessíveis.
- Confirmação de exclusão e estado vazio evitam comportamento confuso ou surpreendente durante a avaliação.

### Negative

- Acoplamento a Angular Material como dependência de UI — aceito, pois é uma biblioteca oficial do ecossistema Angular, não uma dependência de terceiros exótica.
- Ausência de NgRx significa que, se a aplicação crescer para múltiplas features com estado compartilhado complexo no futuro, essa decisão precisaria ser revisitada — aceito como não aplicável ao escopo atual.

## Requirements Impacted

UI-001, UI-002, UI-003, UI-004, UI-005, UI-006, NFR-005

## Ambiguities Resolved

AQ-012, AQ-013

## SDD Implications

- Definir o layout exato da tela (grid, campos de filtro, posição de botões de ação).
- Definir o texto e o comportamento exato do diálogo de confirmação de exclusão.
- Definir a mensagem exata de estado vazio e de erro.
- Definir a estrutura de serviços/Signals do módulo de Holidays (nomes de arquivos, componentes).
