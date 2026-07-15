# TASK-023 — Observability: Global Exception Handling and Problem Details

## Status

VERIFIED

## Objective

Implementar o middleware global de tratamento de exceções, retornando respostas no formato RFC 7807 Problem Details para todos os cenários de erro já existentes na API.

## Why

Padroniza o formato de erro para toda a API (OPT-001, EVAL-003) e substitui o comportamento padrão de validação usado provisoriamente em TASK-017/020 por um formato consistente e testável.

## Requirements

OPT-001, NFR-003

## SDD References

SDD-007
- BR-005
- BR-006
- BR-008
- AC-004
- AC-007

## ADR References

ADR-010 (Observability and Error Handling)

## Dependencies

TASK-021

## Scope

- Configurar `UseExceptionHandler` + `AddProblemDetails()` no `Program.cs` da API.
- Garantir que exceções não tratadas resultem em `500` com Problem Details genérico (sem detalhes internos da exceção no corpo), e um log de nível Error com `traceId` no servidor.
- Garantir que os cenários já existentes de `400`/`404`/`409` (TASK-017 a TASK-021) continuem retornando esses status codes, agora no formato Problem Details/`ValidationProblemDetails`, sem gerar log de nível Error.

## Out of Scope

- Health check (TASK-024).
- Logs específicos do Worker (TASK-025).

## TDD Cycle

### RED

Testes falham porque o middleware global ainda não está configurado: (a) uma exceção não tratada simulada em um endpoint de teste deve resultar em `500` com corpo Problem Details, sem stack trace exposto; (b) os cenários de validação (`400`) e não encontrado (`404`) já existentes devem continuar funcionando, agora no formato Problem Details, sem gerar log de Error.

### GREEN

Configurar o middleware global mínimo para os testes passarem.

### REFACTOR

Nenhuma extração adicional necessária.

## Test Scenarios

- **TS-001**
  Given: uma rota de teste que lança uma exceção não tratada.
  When: a requisição é feita.
  Then: a resposta é `500` com corpo Problem Details genérico (sem detalhes internos), e um log de nível Error com `traceId` é registrado no servidor (AC-004).

- **TS-002**
  Given: uma requisição `POST /api/holidays` com `name=""` (já coberta em TASK-017).
  When: a requisição é feita.
  Then: a resposta é `400` no formato `ValidationProblemDetails`, e nenhum log de nível Error é gerado para esse cenário (AC-007).

## Implementation Notes

- Falhas de validação/conflito/não encontrado (`400`/`404`/`409`) não geram log de Error — apenas exceções verdadeiramente não tratadas (SDD-007 BR-006).
- Nenhuma stack de observabilidade externa é introduzida (ADR-010).

## Expected Files

- `src/HolidayHub.Api/Program.cs` (modificado)
- `tests/HolidayHub.Api.Tests/GlobalExceptionHandlingTests.cs`

## Validation Commands

```
dotnet test tests/HolidayHub.Api.Tests
dotnet build
```

## Acceptance Checklist

- [x] TS-001 implementado e verde
- [x] TS-002 implementado e verde
- [x] build executado com sucesso
- [x] regressão dos testes existentes executada (todos os testes de TASK-017 a TASK-021 continuam verdes)
- [x] nenhum requisito fora do escopo implementado

## Harness Impact

None (comportamento de erro verificado indiretamente pelos HCs de CRUD, TASK-033).

## Completion Evidence

- arquivos criados/modificados;
- testes criados: TS-001, TS-002;
- resultado do RED/GREEN;
- resultado da regressão;
- comandos executados;
- commit sugerido.

## Handoff

Conclusão desbloqueia TASK-024 (Observability: health check endpoint).
