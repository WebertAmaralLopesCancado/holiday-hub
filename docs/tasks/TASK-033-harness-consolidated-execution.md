# TASK-033 — Harness: Consolidated Execution of HC-001 to HC-019

## Status

BLOCKED

## Objective

Implementar a execução consolidada e executável do Harness, provando de forma automatizada (build → run → chamar → observar) os 19 Harness Checks catalogados em SDD-006.

## Why

É a verificação de caixa-preta que prova que o sistema montado (não apenas o código testado em isolamento) funciona ponta a ponta, conforme o papel do Harness definido em ADR-009/SDD-006 — distinto e complementar aos testes automatizados já escritos em cada TASK anterior.

## Requirements

OPT-002, NFR-001, NFR-005

## SDD References

SDD-006
- BR-004
- BR-005
- AC-001
- AC-002
- AC-003
- AC-004
- Catálogo mestre de Harness Checks (HC-001 a HC-019) e ordem de execução recomendada

## ADR References

ADR-009 (Testing and Harness Strategy)

## Dependencies

TASK-022, TASK-025, TASK-029, TASK-030, TASK-031, TASK-032

## Scope

- Implementar um script/executável de Harness que, na ordem recomendada por SDD-006, execute e registre evidência para cada HC:
  1. `dotnet build` da solução completa (HC-017) e build do frontend (HC-015).
  2. Suíte de testes automatizados do backend (HC-018) e do frontend (HC-016).
  3. Subida da API e verificação de resposta HTTP (HC-007) e do health check (HC-019).
  4. Execução do Worker contra a API externa real (ou um fake controlado, a critério da implementação) e verificação de que o banco é populado para o `syncYear` corrente (HC-004); execução repetida comprovando idempotência (HC-005); verificação de que um feriado não resolvível é ignorado com log de aviso sem derrubar o processo (HC-006).
  5. Verificação de persistência entre reinícios do processo da API (HC-002) e de unicidade da chave natural após múltiplas sincronizações (HC-003).
  6. Fluxo de CRUD via HTTP real: criação (HC-008), consulta por Id (HC-009), edição com `isManuallyModified` refletido (HC-010), exclusão seguida de `404` (HC-011).
  7. Filtros por nome (HC-012) e por data (HC-013), e paginação de 5 registros por página (HC-014).
  8. Precedência de edição manual sobre uma sincronização subsequente (HC-001), combinando os passos 4 e 6.
- Produzir um relatório indicando, para cada HC, aprovado/reprovado com a evidência observável correspondente (resposta HTTP capturada, trecho de log, contagem de registros).

## Out of Scope

- Qualquer nova funcionalidade de produto — todos os comportamentos já foram implementados e testados nas TASKs anteriores; esta TASK apenas os exercita como um todo, de fora para dentro.
- Testes unitários/integração adicionais de unidade (já cobertos pelas TASKs 002 a 032).

## TDD Cycle

### RED

O "RED" desta TASK é a ausência de uma execução consolidada: hoje, provar que o sistema funciona ponta a ponta exige rodar manualmente vários comandos e observar resultados dispersos; não há um único ponto de verificação que produza um relatório objetivo cobrindo HC-001 a HC-019.

### GREEN

Implementar o script/executável do Harness cobrindo todos os 19 checks na ordem recomendada, cada um produzindo evidência observável, até que a execução completa produza um relatório com todos os HCs aprovados contra o sistema real.

### REFACTOR

Organizar o Harness em etapas nomeadas e independentes (uma por HC ou grupo de HCs relacionados), de forma que uma falha em um HC não impeça a execução e o relato dos demais.

## Test Scenarios

- **TS-001**
  Given: a solução e o frontend em seu estado atual (após TASK-032).
  When: o Harness é executado do início ao fim.
  Then: um relatório é produzido listando HC-001 a HC-019, cada um com status aprovado/reprovado e evidência observável associada (SDD-006 AC-004).

- **TS-002**
  Given: o Harness em execução.
  When: a etapa de build (HC-017/HC-015) falha propositalmente (cenário de verificação do próprio Harness).
  Then: o relatório indica a falha nesses HCs especificamente, e os HCs subsequentes que dependem de um binário buildado não são executados (ou são marcados como bloqueados), sem interromper o relatório de forma não informativa.

## Implementation Notes

- O Harness executa contra o sistema real, buildado e em execução — nunca contra um host de teste em processo (ADR-009 BR-004/SDD-006).
- A ordem de execução deve seguir a tabela "Ordem de execução recomendada do Harness" de SDD-006.
- Nenhuma funcionalidade nova é implementada aqui — qualquer HC que não passe indica um defeito em uma TASK anterior, a ser corrigido nela, não contornado nesta TASK.

## Expected Files

- `harness/run-harness.*` (script ou executável, linguagem/formato a critério do Codex)
- `harness/checks/` (implementação de cada HC ou grupo de HCs)
- `harness/README.md` (como executar e interpretar o relatório)

## Validation Commands

```
dotnet build
dotnet test
ng build
ng test
```
(executados pelo próprio script do Harness como parte de sua execução consolidada; comandos adicionais de subida de processo/HTTP a critério da implementação, documentados em `harness/README.md`)

## Acceptance Checklist

- [ ] TS-001 implementado e verde
- [ ] TS-002 implementado e verde
- [ ] build executado com sucesso
- [ ] regressão dos testes existentes executada
- [ ] nenhum requisito fora do escopo implementado
- [ ] todos os HC-001 a HC-019 relatados (aprovado ou reprovado com evidência)

## Harness Impact

HC-001, HC-002, HC-003, HC-004, HC-005, HC-006, HC-007, HC-008, HC-009, HC-010, HC-011, HC-012, HC-013, HC-014, HC-015, HC-016, HC-017, HC-018, HC-019 (esta TASK é a execução consolidada de todos).

## Completion Evidence

- arquivos criados/modificados (script/executável do Harness);
- relatório de execução completo (todos os 19 HCs com status e evidência);
- resultado do RED (ausência de execução consolidada antes da TASK);
- resultado do GREEN (relatório completo produzido);
- resultado da regressão (suítes de teste de todas as TASKs anteriores permanecem verdes);
- comandos executados;
- commit sugerido.

## Handoff

Conclusão desbloqueia TASK-034 (Documentation: final README).
