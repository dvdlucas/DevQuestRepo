# ADR 002 • Persistência relacional e organização por camadas

Aceita. Substitui a ADR 001. A aplicação continua individual, local, sem autenticação. A tabela Users tem uma linha. O nome do projeto de aplicação segue a convenção de classes com sufixo App. Serviços coordenam as regras de cada área. A jornada agrega estudo, resgate e extrato pois todos dependem do mesmo saldo e versão.

## Dados

- Users e Streaks guardam versão, progresso e sequência.
- StudyPlans, StudyDays, Modules, LearningResources, Questions e QuestionOptions definem a trilha. Os IDs dos módulos e das recompensas são contíguos a partir de zero. Preserve a ordem e a identificação da folga. O painel ainda pressupõe nove dias com dois módulos cada.
- AssessmentAttempts registra o resultado de cada questão das novas tentativas válidas. UserModuleProgress registra aprovações e revisões.
- Rewards, RewardRedemptions e XpTransactions formam a loja e o extrato. O saldo é a soma de Delta.
- CodeExercises fornece o código inicial. CodeSubmissions e InterviewAnswers guardam a última versão de cada rascunho por usuário e atividade. Não há histórico de edições.

## Atualização

O EF Core cria as tabelas. DatabaseSeed importa a jornada antiga na inicialização do servidor se Users estiver vazia. Uma transação protege a importação. Um histórico inconsistente interrompe a operação. O documento dbo.Journey permanece congelado e o sistema não o atualiza mais. As tentativas antigas sem registro não são reconstruídas. O arquivo curso.json e Checkout.txt são recursos de carga inicial em Core/DevQuest.Repository/Seeds. Para atualizar bancos já instalados, prepare migration de dados. A aplicação lê o material do SQL.

Faça backup antes da troca. Para voltar à versão anterior, restaure o banco de antes da migração junto com os binários anteriores. A migration bloqueia rollback destrutivo automático. As alterações feitas depois da troca precisam ser exportadas separadamente.

Os rascunhos existentes no navegador são sincronizados ao abrir cada aula naquela origem se ainda não existir uma cópia no banco. Uma edição local pendente tem prioridade. Evite editar em duas abas ao mesmo tempo. A última gravação vence. A sincronização com o servidor local é independente dos envios de compilação e análise.
