# DevQuest

Estudos para entrevistas de desenvolvimento com uma trilha de nove dias, avaliações e recompensas pessoais. Aplicação individual em português com Angular 20, ASP.NET Core 9 e SQL Server.

![Tela da trilha de estudos](docs/preview.png)

## Jornada

Cada dia inclui dois módulos de 60 minutos e um laboratório opcional. Cada aprovação exige as duas respostas corretas e rende 100 XP. Após os 18 módulos, a revisão diária mantém a ofensiva. Os resgates são registros pessoais. O sistema não executa compras nem código enviado pelo estudante.

## Prática de SOLID e entrevista

Acesse /aula/0. O editor CodeMirror inclui código inicial, critérios, restauração e análise sintática. Compilar C# usa Roslyn 4.8 com referências básicas do .NET, sem pacotes externos. Gera uma biblioteca em memória e descarta o resultado. Os diagnósticos mostram até oito erros por vez. A análise estrutural usa uma rubrica de injeção por método. Uma solução alternativa válida pode não corresponder a essa rubrica. Os testes de comportamento continuam manuais.

O editor e a entrevista guardam uma cópia local e sincronizam o último rascunho com o SQL Server. Rascunhos antigos são importados ao abrir cada módulo no navegador e na porta originais. Não exponha a API na internet.

Com o servidor de testes em 5198, execute node e2e/practice.mjs em src/frontend. Veja [especificação](docs/specs/003-pratica-solid.md).

## Planejamento e API

Consulte o [roadmap das cinco fases e onze sprints](docs/ROADMAP.md), a [especificação da primeira entrega](docs/specs/006-fase-1-api.md) e o [guia de configuração e diagnóstico](docs/decisions/004-api-operacao.md).

Com o perfil Development do Visual Studio ou o comando dotnet watch abaixo, abra [Swagger UI](http://localhost:5187/swagger/index.html). O documento [OpenAPI v1](http://localhost:5187/swagger/v1/swagger.json) descreve as operações da API. O servidor integrado usa Production por padrão e mantém o Swagger desativado.

A conexão padrão está em [appsettings.json](src/backend/API/DevQuest.API/appsettings.json). Para alterá-la na sessão, defina a variável de ambiente ConnectionStrings__DefaultConnection. A variável legada DEVQUEST_SQL continua tendo prioridade quando preenchida. Os registros da API são emitidos em JSON no console. Use o traceId de uma falha para encontrar a chamada correspondente.

## Editor de trilhas

Abra **Trilhas** para criar, ordenar e arquivar rascunhos de dias e módulos. É possível preencher o guia, o exercício, os links, a pergunta de entrevista e o código inicial. Salve a trilha, preencha o questionário de cada módulo e selecione **Publicar versão salva**. Na lista **Publicadas**, selecione **Estudar** para trocar a trilha ativa. Cada versão tem progresso próprio. Saldo, ofensiva e histórico são compartilhados. Ao iniciar o backend, a migration `PublishStudyPlans` atualiza o catálogo. [Especificação da publicação](docs/specs/010-publicar-trilhas.md). [Especificação do editor](docs/specs/009-rascunhos.md)

## XP e atualização do banco

A seção `Xp` do appsettings.json controla a aprovação, a revisão e a penalidade por falta. Veja [como configurar os valores e conferir a auditoria](docs/decisions/006-xp-auditoria.md). Se usar o pacote integrado, compile novamente após editar a configuração ou use variáveis de ambiente antes de iniciar.

**Faça backup do banco existente antes de iniciar a nova versão.** A API aplica a migration `AuditEditableEntities` automaticamente. Ela preserva as datas de atualização dos rascunhos e mantém datas antigas desconhecidas como nulas.

## Início rápido no Windows

Use .NET SDK 9, Node 22.15 ou compatível, npm e SQL Server LocalDB com a instância MSSQLLocalDB. Execute na raiz do repositório, em PowerShell.

```powershell
./scripts/build.ps1 -Install
./start.cmd
```

Abra [localhost:5187](http://localhost:5187). Encerre com Ctrl+C. O script gera a versão local em `artifacts/app`. Execute o build novamente após alterações, com a aplicação parada. O primeiro acesso ao servidor aplica as migrations ao banco DevQuestStudy. O servidor importa o progresso do protótipo e preserva a tabela antiga como referência. Faça backup antes de atualizar um banco existente.

### Desenvolvimento com recarga automática

Use dois terminais na raiz.

```powershell
dotnet watch --project src/backend/API/DevQuest.API
```

```powershell
cd src/frontend
npm ci
npm start
```

Abra [localhost:4200](http://localhost:4200). O proxy do Angular encaminha /api para a porta 5187. A versão local integrada e o servidor de desenvolvimento da API disputam essa porta, então execute apenas um deles por vez.

### SQL Server em Docker (opcional)

Para usar o serviço Developer do Compose, configure MSSQL_SA_PASSWORD no ambiente, leia e aceite os termos do SQL Server antes de iniciar o serviço. Execute `docker compose up -d sql`. Aguarde o SQL Server aceitar conexões. Para uso local com a senha já definida, no PowerShell:

```powershell
$env:DEVQUEST_SQL = "Server=localhost,14333;Database=DevQuestStudy;User ID=sa;Password='$env:MSSQL_SA_PASSWORD';TrustServerCertificate=True"
```

Para os testes em outro servidor, configure DEVQUEST_TEST_SQL com uma conexão exclusiva de desenvolvimento com permissão para criar bancos. A suíte cria e remove somente o banco com nome aleatório que gerou. O padrão é LocalDB. Nunca versione senhas. O sistema é individual e sem autenticação, mantenha-o em localhost.

## Organização

Abra [a solução](src/backend/DevQuest.sln) e siga [uma resposta do controller ao banco](docs/architecture/README.md). Acompanhe [um resgate com saldo insuficiente](docs/decisions/005-result.md). Veja os [critérios de migração](docs/specs/004-relacional.md).

| Diretório | Responsabilidade |
| --- | --- |
| src/backend/API | Controllers v1, injeção de dependência, contratos de entrada e saída |
| src/backend/App | JourneyApp e PracticeApp com interfaces próprias |
| src/backend/Core/DevQuest.Entities | Agregado Journey e entidades relacionais |
| src/backend/Core/DevQuest.Services | Serviços, análise C# e validadores FluentValidation |
| src/backend/Core/DevQuest.Repository | EF Core, carga inicial, migrations, transações e Dapper |
| src/backend/Core/Interface | Interfaces de serviços e repositórios |
| src/frontend/src/app | Funcionalidades, serviços e componentes compartilhados |
| tests | Testes xUnit de domínio, integração e arquitetura |
| docs | Especificações, arquitetura e decisões |
| .github/workflows | Compilação, lint e testes no GitHub Actions |

## Verificação

```powershell
dotnet test src/backend/DevQuest.sln -c Release
cd src/frontend
npm ci
npm run lint
npm run format:check
npm run build
```

Para testar no Edge com dados descartáveis, após a compilação integrada abra um terminal na raiz e execute:

```powershell
cd artifacts/app
$env:DEVQUEST_SQL = 'Server=(localdb)\MSSQLLocalDB;Database=DevQuestBrowser_' + [guid]::NewGuid().ToString('N') + ';Integrated Security=true;TrustServerCertificate=true'
dotnet DevQuest.API.dll --urls http://localhost:5198
```

Em um segundo terminal na raiz:

```powershell
cd src/frontend
$env:DEVQUEST_TEST = 'isolated'
node e2e/practice.mjs
npm run e2e
```

O teste grava quatro aprovações e um resgate. Use uma base nova a cada execução. O teste de navegador não apaga a base. O servidor pessoal usa 5187.

## Evolução

Leia [AGENTS.md](AGENTS.md), [regras da jornada](docs/specs/001-jornada.md), [critérios da migração](docs/specs/002-monorepo.md), [arquitetura](docs/architecture/README.md) e [decisão sobre persistência](docs/decisions/002-relational.md). Para criar uma migration, restaure a ferramenta com `dotnet tool restore` e execute `dotnet ef migrations add Nome --project src/backend/Core/DevQuest.Repository --startup-project src/backend/API/DevQuest.API --output-dir Context/Migrations`. Revise o SQL antes de aplicar em dados pessoais.
