# 005 • Result para recusas esperadas

Decisão adotada na [especificação 007](../specs/007-result.md).

Um pedido de resgate pode chegar com dados válidos e saldo insuficiente. O domínio precisa informar o motivo ao chamador para que a transação seja revertida e a API responda com uma mensagem útil.

## Como acompanhar um resgate no depurador

1. Em `JourneyApp.RedeemAsync`, o validator verifica a entrada. Um pedido inválido retorna `Failure.InvalidInput` antes de abrir a transação.
2. Em `JourneyService.RedeemAsync`, o serviço carrega a jornada e verifica a versão. Em `Journey.Buy`, compare o saldo ao custo. Com 100 XP para um prêmio de 400, a entidade devolve `Failure.InsufficientBalance`.
3. A `UnitOfWork` só confirma a transação em caso de sucesso. Se receber uma falha, o descarte da transação reverte até gravações intermediárias e o rastreamento do EF é limpo. A próxima tentativa pode usar a mesma versão.
4. A App usa `Map` para criar o DTO apenas no sucesso. No controller, `ResultHttp` converte o motivo em HTTP 409 com `code` igual a `business_rule`, mensagem em `error` e `traceId`. O Angular continua recebendo o mesmo formato.

## Como escolher o retorno

Use `Result` quando não houver conteúdo e `Result<T>` para uma operação que devolve dados. Uma tentativa válida com um erro no questionário deve ser registrada. Ela retorna sucesso com a correção e sem crédito de XP. Uma tentativa em módulo bloqueado retorna falha.

Ao incluir um motivo em `Failure`, defina sua tradução em `ResultHttp` e cubra o contrato HTTP e os efeitos no banco. Deixe falhas técnicas inesperadas chegarem ao middleware. A consulta simples de histórico continua retornando a coleção diretamente.

Os testes de referência ficam em `JourneyTests`, `RedemptionTests`, `SubmissionTests` e `ApiContractTests`.
