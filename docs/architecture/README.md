# Como acompanhar uma resposta no Visual Studio

Abra [DevQuest.sln](../../src/backend/DevQuest.sln) e selecione DevQuest.API como projeto de inicialização. Com a aplicação integrada desligada, use F5 e abra o Angular na porta 4200. Coloque os pontos de interrupção na ordem abaixo. Use um banco de desenvolvimento para evitar alterar seu saldo.

| Etapa | Arquivo | O que observar |
| --- | --- | --- |
| 1 | [JourneyController](../../src/backend/API/DevQuest.API/Controllers/v1/JourneyController.cs) | Submit recebe POST /api/v1/journey/submit e encaminha o request a IJourneyApp. |
| 2 | [SubmitLessonRequest](../../src/backend/API/DevQuest.API.Model/Request/Journey/SubmitLessonRequest.cs) | Id identifica o módulo a partir de zero. Version vem da última leitura. |
| 3 | [JourneyApp](../../src/backend/App/DevQuest.Application/JourneyApp.cs) | SubmitAsync valida a entrada e abre a unidade de trabalho. |
| 4 | [SubmitLessonValidator](../../src/backend/Core/DevQuest.Services/Validator/Journey/SubmitLessonValidator.cs) | Confira o limite de tamanho e o tratamento de texto vazio. Uma entrada inválida recebe HTTP 400. |
| 5 | [UnitOfWork](../../src/backend/Core/DevQuest.Repository/Context/UnitOfWork.cs) | Uma transação começa antes da leitura do usuário e termina após gravar os dados. |
| 6 | [JourneyService](../../src/backend/Core/DevQuest.Services/JourneyService.cs) | SubmitAsync abre o dia, confere a versão e verifica a alternativa. |
| 7 | [JourneyRepository](../../src/backend/Core/DevQuest.Repository/Repository/JourneyRepository.cs) | LoadForUpdateAsync bloqueia a linha do usuário até o commit e monta a jornada. |
| 8 | [CourseRepository](../../src/backend/Core/DevQuest.Repository/Repository/CourseRepository.cs) | Carrega a trilha do SQL e ordena a alternativa correta primeiro para uso interno. |
| 9 | [Journey](../../src/backend/Core/DevQuest.Entities/Journey.cs) | Submit protege a progressão e concede XP quando ambas as respostas estão corretas. |
| 10 | [JourneyService](../../src/backend/Core/DevQuest.Services/JourneyService.cs) | Inspecione AddAttempt e o trecho que registra progresso, crédito e ofensiva antes do commit. |
| 11 | [JourneyMapper](../../src/backend/App/DevQuest.Application/JourneyMapper.cs) | Após o commit, a App usa o mapper para embaralhar opções e omitir o gabarito. |

Veja também [a divisão de responsabilidades](../decisions/003-app-services.md). Nos rascunhos, acompanhe PracticeApp.SaveDraftAsync, PracticeService.SaveDraftAsync e DraftRepository.LoadAsync.

Para comparar os caminhos, envie uma resposta escrita incorreta com uma alternativa válida. Apenas AssessmentAttempts deve ganhar uma linha. Após a resposta correta, confira o novo registro em UserModuleProgress e o crédito em XpTransactions.

## Contratos

O projeto API.Model define Request e Response. App/Interface contém os contratos usados pelos controllers. Core/Interface separa contratos de services e repositories. O [registro de dependências](../../src/backend/API/DevQuest.API/Extensions/DependencyInjection.cs) mostra quais classes implementam cada interface. As regras de XP ficam no agregado. As consultas de histórico usam Dapper. O contexto e a unidade de trabalho usam EF Core.

| Rota atual | Função |
| --- | --- |
| GET /api/v1/journey | Reconciliar dias encerrados e abrir a trilha |
| POST /api/v1/journey/submit | Conferir respostas e registrar tentativa |
| POST /api/v1/journey/redeem | Debitar saldo e gravar resgate |
| GET /api/v1/journey/history | Ler extrato em ordem decrescente |
| GET ou PUT /api/v1/practice/drafts/{id} | Recuperar ou salvar o código e a entrevista de um módulo |
| POST /api/v1/practice/solid/review | Conferir estrutura por sintaxe |
| POST /api/v1/practice/solid/compile | Compilar em memória sem executar |

As rotas antigas continuam disponíveis. O Angular usa os endpoints versionados. Para mudar o catálogo inicial, veja [a decisão de migração](../decisions/002-relational.md).

## Recusas de negócio

Siga [um resgate no depurador](../decisions/005-result.md). O domínio informa o motivo da recusa, a UnitOfWork confirma apenas operações bem-sucedidas e a API traduz o motivo para HTTP. Uma resposta errada no questionário é uma tentativa válida e fica registrada sem conceder XP.
