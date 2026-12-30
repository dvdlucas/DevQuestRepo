# Desenvolvimento orientado por especificação

Antes de implementar, leia docs/specs e descreva o comportamento com exemplo e contraexemplo. Escreva a regressão primeiro. Registre decisões relevantes em docs/decisions. Execute as verificações do README e relate resultados reais.

- API/DevQuest.API/Controllers/v1 traduz HTTP. Injete I<Área>App. Cadastre os serviços em Extensions/DependencyInjection.cs. Contratos externos ficam em API/DevQuest.API.Model/Request e Response.
- App coordena validação, transação e mapeamento de respostas. Injete somente interfaces de Services, IValidator<T> e IUnitOfWork. Services acessam repositories, consultam o relógio, decidem regras e alteram entidades. Repositories cuidam da persistência. As aplicações recebem IValidator<T> por injeção. Validadores ficam em Core/DevQuest.Services/Validator por área.
- Entidades usam somente a biblioteca padrão. Preserve regras de saldo, sequência e bloqueio em Journey. Interfaces de serviço e de repositório ficam em Core/Interface. Não dependa de implementações SQL nas classes App ou Services.
- Para recusas esperadas, retorne Result com Failure. Mapeie a resposta HTTP em ResultHttp e teste o rollback. Consulte docs/decisions/005-result.md.
- EF Core e Dapper ficam em Core/DevQuest.Repository. Mantenha transação única por caso de uso e queries parametrizadas. Teste migrations em banco descartável antes da instalação. Preserve dados, IDs e histórico. Faça backup.
- Frontend Angular standalone e tipagem estrita. Não execute código do estudante. Nunca grave credenciais, respostas ou código em logs. Armazene rascunhos somente no navegador e no banco configurado pelo usuário.
- Não publique conteúdo privado ou binários. Não use o banco pessoal para testes que concedem XP ou fazem resgates.
