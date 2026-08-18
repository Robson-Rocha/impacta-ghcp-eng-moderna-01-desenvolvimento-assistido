---
description: "Cria um único endpoint na API do catálogo de treinamentos a partir de um contrato explícito"
name: "Criar endpoint de treinamento"
argument-hint: "Informe operação, rota, contrato e validação"
agent: "agent"
---

Implemente exatamente um endpoint na API do catálogo de treinamentos.

## Entradas

- Operação: `${input:operation:operação HTTP e objetivo do endpoint}`
- Rota: `${input:route:método e caminho da rota}`
- Contrato: `${input:contract:entrada, respostas, status HTTP e regras de negócio aprovadas}`
- Validação: `${input:validation:comando ou cenário que comprova o contrato}`

## Instruções

1. Leia e preserve as [repository instructions](../copilot-instructions.md) e a
   [especificação do catálogo](../../docs/specs/training-catalog-vertical-slice.md).
2. Antes de propor mudanças, inspecione o endpoint de criação existente em
   [TrainingEndpoints.cs](../../src/TrainingCatalog.Api/Trainings/TrainingEndpoints.cs),
   seus modelos, armazenamento e testes. Use suas convenções já validadas para
   resultados tipados, erros por campo, metadados OpenAPI, abstração de
   armazenamento e testes.
3. Compare as entradas com a especificação. Se houver conflito, regra ausente,
   contrato ambíguo ou decisão aberta necessária, pare antes de editar, descreva
   objetivamente a lacuna e peça esclarecimento. Não invente comportamento.
4. Antes de editar, apresente:
   - o entendimento da operação e do contrato;
   - o plano mínimo;
   - os arquivos que serão criados ou alterados e a razão de cada mudança;
   - a validação que será executada.
5. Implemente somente o endpoint informado nesta invocação. Não crie endpoints
   auxiliares, não altere contratos existentes e não refatore código não
   relacionado.
6. Preserve a estrutura simples e as dependências existentes. Não adicione
   bibliotecas sem necessidade explícita, justificativa e compatibilidade com a
   plataforma documentada.
7. Adicione ou ajuste apenas os testes necessários para comprovar o contrato
   informado. Quando aplicável, demonstre primeiro que o teste falha pelo motivo
   esperado e depois faça a menor implementação que o torne válido.
8. Execute a validação informada. Se ela não for executável, não estiver
   documentada ou exigir detalhes ausentes, peça esclarecimento em vez de
   substituí-la silenciosamente.
9. Ao concluir, informe:
   - arquivos alterados;
   - resultado da validação;
   - evidência de cada status e corpo de resposta previsto;
   - relação entre o resultado observado e o contrato informado;
   - qualquer desvio, limitação ou decisão ainda pendente.
