# CORRECTION-UI-001 — Material Design redesign

## Problema

A tela de gestão de feriados utilizava controles HTML com pouco acabamento, ações textuais e paginação visualmente desconectada da tabela. A interface não possuía shell, container, cards ou identidade visual consistente.

## Escopo

Correção exclusivamente frontend de layout, tema, componentes Angular Material, textos, acessibilidade, responsividade e testes observáveis. Contratos HTTP, `HolidayApiService`, paginação e filtros server-side, fluxos funcionais de edição e exclusão, backend, Worker e Harness foram preservados.

## Arquivos alterados

- `frontend/holiday-hub-web/src/app/app.ts`
- `frontend/holiday-hub-web/src/app/app.spec.ts`
- `frontend/holiday-hub-web/src/app/features/holidays/holiday-list.component.{ts,html,scss,spec.ts}`
- `frontend/holiday-hub-web/src/app/features/holidays/holiday-edit-dialog.component.{ts,spec.ts}`
- `frontend/holiday-hub-web/src/app/shared/confirm-dialog.component.{ts,spec.ts}`
- `frontend/holiday-hub-web/src/index.html`
- `frontend/holiday-hub-web/src/styles.scss`

## Decisões visuais

- Toolbar Material com identidade HolidayHub e contexto da página.
- Container centralizado e responsivo sobre fundo neutro.
- Cards separados para filtros e resultados.
- Campos Material com labels reais; ações com botões, ícones, tooltips e `aria-label` contextual.
- Barra de progresso no card, estados vazio e erro com hierarquia visual própria.
- Paginator integrado ao card e tabela com scroll horizontal em telas estreitas.
- Dialogs responsivos com título, conteúdo, ações e tratamento visual consistente.
- Paleta clara com azul primário, superfícies brancas, bordas suaves e tokens CSS locais.
- Interface visível padronizada em português.

## Comportamento preservado

- Paginação server-side com cinco registros e tradução de página zero-based para one-based.
- Filtros server-side por nome e data civil.
- Data transportada como string `yyyy-MM-dd`, sem `Date` ou conversão de timezone.
- Mesmos handlers, requests e resultados dos fluxos de edição e exclusão.
- Nenhuma alteração em `HolidayApiService` ou no contrato da API.

## TDD e validação automatizada

- Baseline: 19 testes frontend aprovados; build aprovado; bundle inicial de 666,82 kB.
- RED: 22 testes descobertos, 15 aprovados e 7 falhos pela ausência dos novos elementos observáveis.
- GREEN: 22 testes frontend aprovados e nenhuma falha.
- Build final: aprovado; bundle inicial de 715,02 kB, diferença de +48,20 kB; warning do budget de 500 kB mantido.
- Backend: build aprovado com 0 warnings e 0 errors; 88 testes aprovados e 0 falhas.

## Validação visual

O servidor Angular iniciou corretamente em `http://127.0.0.1:4214/holidays`. A conexão com o navegador integrado não estava disponível nesta sessão, portanto a inspeção interativa de desktop, tablet, mobile e dialogs não pôde ser concluída por automação visual. A estrutura responsiva foi verificada por regras de layout e media queries, e toolbar, filtros, tabela, ações, paginação e dialogs foram cobertos por testes observáveis baseados em textos, labels e atributos ARIA.

## Observações preservadas

- O warning do budget permanece não bloqueante; o limite não foi alterado.
- O gap conhecido de proxy/CORS local não foi corrigido.
