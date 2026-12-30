# 006 • Fase 1, primeira entrega da API

Como desenvolvedor, quero trocar o banco sem editar C#, explorar os contratos no ambiente local e correlacionar falhas com os logs. Esta entrega mantém os endpoints e o esquema de dados.

## Aceite

1. Em uma instalação padrão, a chave ConnectionStrings:DefaultConnection aponta para DevQuestStudy no LocalDB. A variável legada DEVQUEST_SQL tem precedência quando preenchida. Na ausência das duas configurações, falhar antes de abrir uma conexão, sem imprimir o valor.
2. Em Development, GET /swagger/index.html e /swagger/v1/swagger.json respondem 200. A especificação contém as sete operações versionadas. Não duplicar aliases antigos na documentação. Fora de Development, o prefixo /swagger responde 404 mesmo com o fallback do Angular.
3. Registrar eventos estruturados com rota, método, status HTTP, tempo e traceId. Nunca incluir corpo, query string, gabarito ou conexão. Não gravar arquivos de log no repositório.
4. A API preserva a propriedade error lida pelo Angular. Para uma resposta em branco, retornar 400 com código e identificador de rastreio. Para versão antiga, retornar 409. Um erro inesperado não pode expor detalhes internos. A validação automática do MVC também deve seguir o formato.
5. Executar testes de regressão com host isolado e sem acesso ao banco pessoal. Conferir os dois ambientes e verificar que uma requisição inválida não chega ao domínio.

## Fora desta entrega

O Result Pattern para erros esperados, parâmetros de XP e auditoria relacional ficam nos próximos itens da fase 1. Não há migration nem mudança de regra de estudo nesta etapa.
