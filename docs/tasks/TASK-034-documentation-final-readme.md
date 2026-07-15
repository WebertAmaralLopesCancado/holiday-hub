# TASK-034 — Documentation: Final README

## Status

BLOCKED

## Objective

Escrever o README final do repositório com instruções básicas de execução da aplicação (backend, Worker, frontend, banco de dados).

## Why

Atende diretamente DEL-004 ("Instruções básicas para execução da aplicação"), o único item de "Entrega" do documento fonte que exige conteúdo autoral além do próprio código já produzido pelas TASKs anteriores.

## Requirements

DEL-004

## SDD References

Nenhuma — DEL-004 é um requisito de logística de entrega sem Software Design Document associado (decisão registrada em `docs/sdd/README.md` e refletida em `docs/TRACEABILITY.md`).

## ADR References

Nenhum ADR específico — o conteúdo do README reflete decisões já tomadas (ADR-001 a ADR-010), sem introduzir nenhuma nova.

## Dependencies

TASK-033

## Scope

- Escrever/atualizar `README.md` na raiz do repositório com: visão geral do projeto; como restaurar/buildar a solução .NET (`dotnet build`); como aplicar/observar as migrations (aplicadas automaticamente pelos hosts, TASK-015/016); como executar a API e o Worker; como instalar e executar o frontend Angular (`ng serve`/`ng build`); como executar os testes automatizados (`dotnet test`, `ng test`); como executar o Harness (`harness/README.md`, TASK-033); configuração mínima necessária (ex.: intervalo do Worker, URL da API externa).

## Out of Scope

- Qualquer alteração de código ou configuração de comportamento do sistema.
- Documentação de arquitetura detalhada (já coberta por `docs/adr/` e `docs/sdd/` — o README apenas referencia esses documentos, não os duplica).

## TDD Cycle

### RED

Não aplicável — README é conteúdo documental, sem comportamento testável por TDD.

### GREEN

O README existe e contém, no mínimo, todas as seções listadas em Scope. Validação objetiva: seguir literalmente os passos do README em um ambiente limpo deve resultar em build bem-sucedido do backend e do frontend, e na execução da API/Worker.

### REFACTOR

Não aplicável.

## Test Scenarios

- **TS-001**
  Given: um ambiente limpo com apenas o repositório clonado.
  When: os passos do README são seguidos literalmente (restaurar, buildar, executar).
  Then: a API, o Worker e o frontend sobem com sucesso, conforme descrito.

## Implementation Notes

- O README deve referenciar `docs/adr/README.md`, `docs/sdd/README.md`, `docs/TRACEABILITY.md` e `harness/README.md` para quem quiser aprofundar, sem duplicar o conteúdo desses documentos.
- Não inventar comandos ou caminhos além dos já estabelecidos pelas TASKs anteriores (ex.: nomes reais de projetos definidos em TASK-001).

## Expected Files

- `README.md` (raiz do repositório, modificado)

## Validation Commands

```
dotnet build
dotnet test
ng build
```
(executados seguindo exatamente os passos descritos no README atualizado)

## Acceptance Checklist

- [ ] TS-001 implementado e verde (passos do README seguidos com sucesso em ambiente limpo)
- [ ] build executado com sucesso
- [ ] regressão dos testes existentes executada
- [ ] nenhum requisito fora do escopo implementado

## Harness Impact

None.

## Completion Evidence

- arquivo modificado (`README.md`);
- resultado da execução dos passos descritos (build/testes/execução bem-sucedidos);
- comandos executados;
- commit sugerido.

## Handoff

Última TASK do plano de implementação — nenhuma TASK subsequente é desbloqueada. Conclusão sinaliza que o HolidayHub está pronto para entrega (DEL-001 a DEL-004).
