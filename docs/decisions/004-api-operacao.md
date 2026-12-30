# ADR 004 • Configuração e diagnóstico da API

Aceita para a primeira entrega da Fase 1. Preserva o Angular, a divisão App/Service e o esquema SQL das ADRs anteriores.

## Banco

O padrão local usa autenticação integrada no banco DevQuestStudy da instância MSSQLLocalDB. A configuração fica em appsettings.json porque o executável publicado pelo script local também precisa desse padrão. Valores de ambiente podem substituí-lo. Em ordem de precedência para a execução usual:

1. DEVQUEST_SQL, quando preenchida, para instalações e scripts antigos.
2. ConnectionStrings__DefaultConnection, variável de ambiente padrão do ASP.NET Core.
3. ConnectionStrings:DefaultConnection dos arquivos appsettings, considerando o ambiente selecionado.

Não registre credenciais em arquivos versionados. Uma configuração ausente ou vazia interrompe a inicialização antes das migrations. Os testes SQL continuam usando DEVQUEST_TEST_SQL em bases descartáveis.

## Documentação da API

Com o perfil de desenvolvimento, abra [Swagger UI](http://localhost:5187/swagger/index.html) ou [OpenAPI JSON](http://localhost:5187/swagger/v1/swagger.json). O documento lista as rotas v1. Os aliases anteriores continuam aceitos. Em produção, o prefixo /swagger retorna 404. A API segue individual e local.

A interface Swagger permite gravar no banco da instância atual. Para experimentar envios, use um banco de desenvolvimento separado. GET /api/v1/journey também pode lançar penalidades pendentes.

## Falhas e logs

O cliente continua lendo error. code fornece a categoria da falha e traceId identifica a chamada. Um exemplo de erro de entrada é:

```json
{
  "code": "validation_error",
  "error": "Confira os campos obrigatórios e o formato dos dados.",
  "traceId": "exemplo"
}
```

| HTTP | Código | Interpretação |
| --- | --- | --- |
| 400 | validation_error | Campos ausentes ou inválidos |
| 408 | timeout | Prazo da operação esgotado |
| 409 | business_rule | Regra recusou a ação, por exemplo saldo insuficiente |
| 429 | practice_busy | Capacidade do compilador local esgotada |
| 500 | internal_error | Falha inesperada, correlacionar pelo identificador |

Serilog escreve JSON no console. O evento de requisição inclui Method, Route, Status, ElapsedMs e TraceId. Route usa o modelo da rota. O evento de erro inesperado inclui o tipo da exceção. A aplicação evita incluir valores de parâmetros, textos de entrevistas, código, gabaritos ou strings de conexão nesses eventos. Não há serviço externo de telemetria.

## Verificação

ApiContractTests usa TestServer em memória. A construção do pipeline foi separada da aplicação de migrations para que os testes de contrato não abram o banco pessoal. A suíte de integração SQL continua validando concorrência, migração e rollback. Para a lista de próximos itens, consulte [o roadmap](../ROADMAP.md).
