# 005 • Apps coordenam e Services aplicam os casos de negócio

- Cada App valida requests, delimita transações e mapeia resultados. Só pode injetar Services, validadores e IUnitOfWork. O relógio, as consultas e as alterações da jornada e dos rascunhos pertencem às Services. Repositórios cuidam de acesso a dados e chaves geradas.
- Exemplo: uma aprovação válida registra uma tentativa, uma progressão e um crédito. Reenvio da mesma versão não gera outro crédito. Uma resposta parcial registra apenas a tentativa.
- Exemplo: um resgate cria o débito e o resgate vinculados na mesma transação. Saldo insuficiente não cria registro.
- A Service bloqueia leitura e escrita de rascunhos em aulas futuras. Alterar a entrevista mantém o código. A entidade Journey continua protegendo saldo, versão, progressão e ofensiva.
- Manter endpoints, DTOs, interface Angular e esquema do banco. Verificar contratos com testes de arquitetura e usar apenas bases descartáveis nos testes de escrita.
