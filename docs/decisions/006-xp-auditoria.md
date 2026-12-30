# 006 • Política de XP e datas de auditoria

A [especificação 008](../specs/008-xp-auditoria.md) encerra os itens de configuração e auditoria da fase 1.

## Configuração local

Edite a seção `Xp` do [appsettings.json](../../src/backend/API/DevQuest.API/appsettings.json) e reinicie a API. Também é possível sobrescrever os valores na sessão do PowerShell que vai iniciar o backend.

```powershell
$env:Xp__Module = '125'
$env:Xp__Review = '40'
$env:Xp__DailyPenalty = '15'
```

Os padrões são 100 por aprovação, 100 por revisão e até 50 por falta. Cada valor deve ser um inteiro entre 1 e 10.000. O limite inferior mantém a identificação de estudo por lançamento positivo. O limite superior é uma escolha inicial para evitar valores acidentais. Campos ausentes usam o padrão. A configuração inválida impede a inicialização.

A API cria uma política imutável na inicialização. O repositório a fornece ao reconstruir a jornada. A entidade decide o valor do crédito ou débito. A resposta da jornada inclui `xp`. O Angular mostra a previsão na trilha e o crédito registrado após acertar tudo.

Alterações valem para os próximos lançamentos, incluindo dias em aberto processados no próximo acesso. Nenhum lançamento gravado é recalculado. O débito nunca excede o saldo.

## Auditoria no SQL Server

Antes da primeira execução com um banco existente, pare a API e faça um backup completo do banco no SQL Server. A API executa as migrations ao iniciar. Para voltar ao estado anterior com todos os dados, restaure o backup junto à versão anterior do aplicativo.

A migration `AuditEditableEntities` abrange usuário, ofensiva, catálogo, código e respostas de entrevista. As datas são do tipo `datetimeoffset`. O EF registra o instante UTC na inclusão e atualiza somente `UpdatedAt` ao editar. A data de criação representa a inclusão na tabela. Registros anteriores à migration mantêm datas desconhecidas nulas. Rascunhos preservam a última atualização conhecida.

A auditoria cobre alterações feitas por `StudyDb.SaveChanges` e `SaveChangesAsync`. Escritas SQL diretas não passam por esse mecanismo. Tentativas, conclusões, resgates e extrato continuam eventos históricos. A regra da ofensiva usa o dia local.
