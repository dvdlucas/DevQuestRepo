# 004 • Camadas explícitas e armazenamento relacional
Manter rotas, XP e critérios. Expor controllers em Controllers/v1, requests e responses separados, classes App, serviços, validação injetada e repositórios. Uma ação HTTP deve poder ser seguida pelo nome da funcionalidade.
- Adotar registros do documento anterior uma vez. Exemplo com 4 aprovações, um resgate e saldo zero deve continuar com 4 módulos, mesmo histórico e mesma versão após duas inicializações. Nunca inventar tentativas ausentes. Preservar o documento original.
- Gravar tentativa parcial sem conceder XP. Em dois envios corretos da mesma versão apenas um pode conceder crédito. Débito e resgate na mesma transação. Validar índices e entradas antes de gravar.
- Curso, gabaritos e loja consultados no banco. Respostas de entrevista e código ficam por módulo e usuário. Preservar rascunhos locais, identificando falhas de sincronização.
- Testar em banco descartável, verificar histórico, build e navegação antes da troca local. Sem publicação externa.
