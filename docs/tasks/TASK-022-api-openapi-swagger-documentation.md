# TASK-022 — API: OpenAPI/Swagger Documentation

## Status

VERIFIED

## Objective

Habilitar a geração de documento OpenAPI e a interface Swagger para a API, usando o suporte nativo do ASP.NET Core.

## Why

Atende ao diferencial opcional OPT-003, sem introduzir nenhuma decisão arquitetural nova (SDD-004, nota de design).

## Requirements

OPT-003

## SDD References

SDD-004
- Design → "Documentação da API (OPT-003, diferencial opcional)"

## ADR References

ADR-010 (Observability and Error Handling — proporcionalidade de ferramentas nativas)

## Dependencies

TASK-021

## Scope

- Habilitar geração de documento OpenAPI e a UI Swagger (ex.: `AddOpenApi()`/Swashbuckle, conforme disponível no template .NET 8 utilizado), ao menos em ambiente de desenvolvimento.
- Verificar, via teste de integração, que o documento OpenAPI é servido com sucesso e inclui os endpoints de `/api/holidays`.

## Out of Scope

- Qualquer anotação/documentação detalhada de schema além do gerado automaticamente pelos DTOs já existentes.
- Qualquer alteração de contrato dos endpoints já implementados.

## TDD Cycle

### RED

Teste falha porque o endpoint de documento OpenAPI ainda não está habilitado: uma requisição ao endpoint de documento OpenAPI deve retornar sucesso.

### GREEN

Habilitar a geração de OpenAPI no `Program.cs` para o teste passar.

### REFACTOR

Nenhuma extração necessária.

## Test Scenarios

- **TS-001**
  Given: a API configurada com documentação OpenAPI habilitada.
  When: uma requisição é feita ao endpoint do documento OpenAPI.
  Then: a resposta é bem-sucedida e o documento lista os endpoints de `/api/holidays`.

## Implementation Notes

- Uso exclusivo de recursos nativos do ASP.NET Core/pacote oficial já compatível com .NET 8 — nenhuma stack de documentação externa.
- Não é uma nova decisão arquitetural (SDD-004) — apenas ativação de um recurso do framework.

## Expected Files

- `src/HolidayHub.Api/Program.cs` (modificado)
- `tests/HolidayHub.Api.Tests/OpenApiDocumentTests.cs`

## Validation Commands

```
dotnet test tests/HolidayHub.Api.Tests
dotnet build
```

## Acceptance Checklist

- [x] TS-001 implementado e verde
- [x] build executado com sucesso
- [x] regressão dos testes existentes executada
- [x] nenhum requisito fora do escopo implementado

## Harness Impact

None.

## Completion Evidence

- arquivos criados/modificados;
- teste criado: TS-001;
- resultado do RED/GREEN;
- resultado da regressão;
- comandos executados;
- commit sugerido.

## Handoff

Conclusão contribui para o pré-requisito de TASK-033 (Harness), junto com as demais TASKs de API/Observability/Frontend.
