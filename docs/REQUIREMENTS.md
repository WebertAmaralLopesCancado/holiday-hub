# HolidayHub Requirements

## 1. Source

- **Documento analisado:** `docs/Teste_Pratico_Dev 1.docx`
- **Título interno do documento:** "Teste Técnico – Desenvolvedor Full Stack"
- **Objetivo declarado do teste:** "Avaliar conhecimentos em desenvolvimento Back-end, Front-end, banco de dados, arquitetura de software, lógica de programação e organização do projeto." O documento também declara liberdade de escolha de tecnologias, padrões de projeto, bibliotecas e ferramentas, e informa que serão considerados "qualidade do código, boas práticas, organização da solução, legibilidade e arquitetura".
- **Data da análise:** 2026-07-15
- **Agente responsável pela análise:** Claude Code (Requirements Analyst / Specification Lead)
- **Versão do documento:** não informada no arquivo fonte (não inventada).

## 2. Functional Requirements

| ID | Requirement | Source | Mandatory |
|----|-------------|--------|-----------|
| FR-001 | Implementar um CRUD completo (Create, Read, Update, Delete) para a entidade de Feriados. | "Implementar um CRUD completo para a entidade de Feriados." | Yes |
| FR-002 | Disponibilizar endpoint(s) de consulta (leitura) dos registros de feriados. | "Disponibilizar endpoints para consulta, edição e exclusão dos registros." | Yes |
| FR-003 | Disponibilizar endpoint(s) de edição (atualização) dos registros de feriados. | "Disponibilizar endpoints para consulta, edição e exclusão dos registros." | Yes |
| FR-004 | Disponibilizar endpoint(s) de exclusão dos registros de feriados. | "Disponibilizar endpoints para consulta, edição e exclusão dos registros." | Yes |
| FR-005 | Criar um Worker Service, Background Service ou Microserviço responsável por consumir periodicamente a API de feriados nacionais. | "Criar um Worker Service, Background Service ou Microserviço responsável por consumir periodicamente a API de feriados nacionais." | Yes |

> **Interpretação registrada:** FR-002/003/004 foram derivados da frase única "Disponibilizar endpoints para consulta, edição e exclusão dos registros", decompondo-a em três capacidades distintas para fins de rastreabilidade. Ver também **AQ-001** quanto à tensão entre "CRUD completo" (FR-001) e a ausência de menção explícita a um endpoint de criação nessa mesma frase.

## 3. Integration Requirements

| ID | Requirement | Source | Mandatory |
|----|-------------|--------|-----------|
| INT-001 | Consumir a API pública externa de feriados nacionais disponível em `http://dadosbr.github.io/feriados/nacionais.json`. | "Utilize a seguinte API pública: http://dadosbr.github.io/feriados/nacionais.json" | Yes |
| INT-002 | A consulta à API externa deve ocorrer de forma periódica (repetida ao longo do tempo), executada pelo Worker/Background Service/Microserviço. | "...responsável por consumir periodicamente a API de feriados nacionais." | Yes |
| INT-003 | A aplicação frontend deve consumir a API desenvolvida na etapa de backend (não a API externa diretamente). | "A aplicação deverá consumir a API desenvolvida na etapa anterior..." | Yes |

## 4. Persistence and Data Requirements

| ID | Requirement | Source | Mandatory |
|----|-------------|--------|-----------|
| DATA-001 | Criar uma tabela no banco de dados contendo os mesmos atributos retornados pela API externa de feriados. | "Criar uma tabela no banco de dados contendo os mesmos atributos retornados pela API." | Yes |
| DATA-002 | Persistir automaticamente os dados retornados pela API externa nessa tabela (sem intervenção manual). | "Persistir automaticamente os dados retornados pela API nessa tabela." | Yes |

## 5. Frontend Requirements

| ID | Requirement | Source | Mandatory |
|----|-------------|--------|-----------|
| UI-001 | Desenvolver uma aplicação frontend (Angular preferencialmente, React ou outro framework à escolha) que consuma a API do backend. | "Desenvolva uma aplicação utilizando Angular (preferencialmente), React ou outro framework de sua preferência." | Yes |
| UI-002 | Exibir os registros em um grid com paginação de 5 registros por página. | "Exibir os registros em um grid com paginação de 5 registros por página." | Yes |
| UI-003 | Permitir a edição dos registros através de um botão ou ícone de edição. | "Permitir a edição dos registros através de um botão ou ícone de edição." | Yes |
| UI-004 | Permitir a exclusão dos registros através de um botão ou ícone de remoção. | "Permitir a exclusão dos registros através de um botão ou ícone de remoção." | Yes |
| UI-005 | Possuir filtro de pesquisa por Nome. | "Possuir filtros para pesquisa por: Nome;" | Yes |
| UI-006 | Possuir filtro de pesquisa por Data. | "Possuir filtros para pesquisa por: ...Data." | Yes |

## 6. Non-Functional Requirements

| ID | Requirement | Source | Classification |
|----|-------------|--------|-----------------|
| NFR-001 | O código deve apresentar qualidade e legibilidade adequadas. | Objetivo: "qualidade do código... legibilidade"; Critérios de Avaliação: "Qualidade e legibilidade do código" | EXPLICIT |
| NFR-002 | A solução/projeto deve estar organizada de forma adequada. | Objetivo: "organização do projeto"; Critérios de Avaliação: "Organização da solução" | EXPLICIT |
| NFR-003 | A aplicação deve refletir boas práticas de arquitetura de software. | Objetivo: "arquitetura de software"; Critérios de Avaliação: "Arquitetura da aplicação" | EXPLICIT |
| NFR-004 | A modelagem do banco de dados deve ser adequada ao domínio de Feriados. | Critérios de Avaliação: "Modelagem do banco de dados" | EXPLICIT |
| NFR-005 | A aplicação (backend, worker e frontend integrados) deve funcionar corretamente de ponta a ponta. | Critérios de Avaliação: "Funcionamento da aplicação" | EXPLICIT |
| NFR-006 | O backend deve expor os dados em formato estruturado (ex.: JSON via HTTP) consumível pelo frontend. | Derivado tecnicamente de INT-003 e UI-002 — necessário para que o frontend consuma a API e exiba os registros em grid. | INFERRED |
| NFR-007 | Os dados sincronizados automaticamente pelo Worker (DATA-002) devem estar disponíveis de forma consistente para os endpoints de consulta (FR-002). | Derivado tecnicamente da necessidade de que a persistência automática e o endpoint de consulta operem sobre a mesma fonte de dados. | INFERRED |

> Nenhuma preferência pessoal de arquitetura foi registrada como NFR. Os itens EXPLICIT refletem apenas linguagem literal do Objetivo e dos Critérios de Avaliação do documento fonte.

## 7. Optional Requirements

| ID | Requirement | Source | Evaluation Impact |
|----|-------------|--------|-------------------|
| OPT-001 | Utilizar boas práticas de desenvolvimento (injeção de dependência, separação de responsabilidades, tratamento de erros, logs, etc.). | "Diferencial: Utilizar boas práticas de desenvolvimento (injeção de dependência, separação de responsabilidades, tratamento de erros, logs, etc.)." | Rotulado explicitamente como "Diferencial" no documento; relaciona-se também ao critério de avaliação "Boas práticas de desenvolvimento" (EVAL-003). Ver **AQ-014**. |
| OPT-002 | Criar testes unitários para os principais métodos. | "Criar testes unitários para os principais metodos." | Diferencial explícito (Seção "3. Avaliação Opcional"). |
| OPT-003 | Utilizar documentação da API (Swagger/OpenAPI). | "Utilizar documentação da API (Swagger/OpenAPI)." | Diferencial explícito (Seção "3. Avaliação Opcional"). |

## 8. Delivery Requirements

| ID | Requirement | Source | Mandatory |
|----|-------------|--------|-----------|
| DEL-001 | Entregar o código-fonte completo. | "Código-fonte completo." | Yes |
| DEL-002 | Entregar script de criação do banco de dados ou migrations. | "Script de criação do banco de dados ou migrations." | Yes |
| DEL-003 | Fornecer link para o repositório (GitHub, GitLab ou Azure DevOps). | "Link para o repositório (GitHub, GitLab ou Azure DevOps)" | Yes |
| DEL-004 | Fornecer instruções básicas para execução da aplicação (README). | "Instruções básicas para execução da aplicação (README)" | Yes |

## 9. Evaluation Criteria

| ID | Criterion | Source |
|----|-----------|--------|
| EVAL-001 | Organização da solução | "Organização da solução;" |
| EVAL-002 | Qualidade e legibilidade do código | "Qualidade e legibilidade do código;" |
| EVAL-003 | Boas práticas de desenvolvimento | "Boas práticas de desenvolvimento;" |
| EVAL-004 | Arquitetura da aplicação | "Arquitetura da aplicação;" |
| EVAL-005 | Modelagem do banco de dados | "Modelagem do banco de dados;" |
| EVAL-006 | Funcionamento da aplicação | "Funcionamento da aplicação." |

## 10. Ambiguities and Open Questions

| AQ ID | Question | Requirement Impact | Needs ADR | Needs SDD | ADR Resolution |
|-------|----------|---------------------|-----------|-----------|----------------|
| AQ-001 | O que significa exatamente "CRUD completo" (FR-001) comparado à lista explícita de endpoints de "consulta, edição e exclusão" — que não menciona um endpoint de criação (create)? A criação deve ter endpoint próprio, ou é considerada satisfeita apenas pela persistência automática do Worker (DATA-002)? | FR-001, FR-002, FR-003, FR-004 | TO BE ANALYZED | TO BE ANALYZED | [ADR-006](adr/ADR-006-application-flow-and-api-contract-strategy.md) |
| AQ-002 | O documento não define a periodicidade exata de execução do Worker Service — "periodicamente" não é quantificado (minutos, horas, diária). | FR-005, INT-002 | YES | TO BE ANALYZED | [ADR-005](adr/ADR-005-worker-execution-and-external-integration.md) |
| AQ-003 | Não está definido o comportamento esperado quando um feriado já existente é encontrado durante uma nova sincronização (upsert, ignorar, duplicar, sobrescrever). | FR-005, DATA-002 | YES | YES | [ADR-004](adr/ADR-004-holiday-identity-and-synchronization.md) |
| AQ-004 | Não está definida a estratégia de identificação única de um feriado (chave natural por data, por nome+data, ou identificador próprio da API externa). | DATA-001, DATA-002, FR-001 | YES | YES | [ADR-004](adr/ADR-004-holiday-identity-and-synchronization.md) |
| AQ-005 | A API externa (`http://dadosbr.github.io/feriados/nacionais.json`) é servida via HTTP (não HTTPS). Não está claro se isso deve ser tratado de alguma forma (ex.: restrições de rede, avisos) ou apenas consumido como está. | INT-001 | TO BE ANALYZED | NO | [ADR-005](adr/ADR-005-worker-execution-and-external-integration.md) |
| AQ-006 | Não está definido o comportamento esperado da aplicação/Worker quando a API externa estiver indisponível (retry, backoff, fallback, log de erro, alertas). | FR-005, INT-001, INT-002 | YES | TO BE ANALYZED | [ADR-005](adr/ADR-005-worker-execution-and-external-integration.md) |
| AQ-007 | Não está claro se uma edição local de um feriado (FR-003) deve ser preservada ou sobrescrita em sincronizações futuras do Worker. | FR-003, FR-005, DATA-002 | YES | YES | [ADR-004](adr/ADR-004-holiday-identity-and-synchronization.md) |
| AQ-008 | Não está definido se a paginação de 5 registros por página (UI-002) deve ser implementada no frontend (client-side, sobre o conjunto completo carregado) ou delegada ao backend (server-side, via parâmetros de página/tamanho). | UI-002, FR-002 | YES | YES | [ADR-006](adr/ADR-006-application-flow-and-api-contract-strategy.md) |
| AQ-009 | Não está definida a responsabilidade pelo filtro por nome (UI-005) — se deve ser implementado no frontend (sobre dados já carregados) ou no backend (via parâmetro de busca). | UI-005, FR-002 | YES | YES | [ADR-006](adr/ADR-006-application-flow-and-api-contract-strategy.md) |
| AQ-010 | Não está definida a responsabilidade pelo filtro por data (UI-006) — se deve ser implementado no frontend ou no backend, e se representa data exata, intervalo, ou apenas o ano do feriado. | UI-006, FR-002 | YES | YES | [ADR-006](adr/ADR-006-application-flow-and-api-contract-strategy.md) |
| AQ-011 | Não está definido o timezone de referência nem o formato de representação das datas dos feriados (como a API externa retorna a data, e como ela deve ser armazenada/exibida). | DATA-001, FR-001, UI-002, UI-006 | YES | YES | [ADR-007](adr/ADR-007-date-representation.md) |
| AQ-012 | Não está definido se a exclusão de um registro (UI-004/FR-004) deve exigir confirmação explícita do usuário no frontend antes de efetivar a remoção. | UI-004 | NO | YES | [ADR-008](adr/ADR-008-frontend-architecture.md) |
| AQ-013 | Não está definido o comportamento esperado da interface/grid quando não existirem registros para exibir (grid vazio, mensagem de "sem resultados", inclusive quando um filtro não retorna correspondências). | UI-002, UI-005, UI-006 | NO | YES | [ADR-008](adr/ADR-008-frontend-architecture.md) |
| AQ-014 | O item "Diferencial: Utilizar boas práticas de desenvolvimento (...)" está posicionado dentro da lista de requisitos obrigatórios da Seção 1 (Back-end), mas rotulado explicitamente como "Diferencial". Não está claro se deve ser tratado como opcional (por rotulagem, refletido em OPT-001) ou como requisito implícito de toda a solução, dado que também aparece nos Critérios de Avaliação (EVAL-003). | OPT-001, EVAL-003 | NO | NO | Not resolved at architecture stage — remains an evaluation-labeling note, no architectural decision required. |

> As perguntas originais permanecem inalteradas (histórico preservado). A coluna "ADR Resolution" foi adicionada nesta etapa (Architecture Decision Records) referenciando o ADR responsável por cada resolução arquitetural. AQ-014 não exige ADR nem SDD — é mantida como nota de rastreabilidade sobre rotulagem do documento fonte.
