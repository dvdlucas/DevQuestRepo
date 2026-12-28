# ADR 001 • Manter o documento da jornada
Aceita. O protótipo grava um único registro com versão e lançamentos. Para preservar instalações e permitir o retorno ao protótipo, a migration inicial adota a tabela existente sem substituir dados. Em banco novo cria a linha 1. O rollback mantém a tabela.

EF Core abre uma transação com UPDLOCK e HOLDLOCK. A versão enviada é validada após a reconciliação dos dias. O histórico é lido com Dapper e OPENJSON, sem carregar o agregado no endpoint de histórico. O JSON cresce com o uso e a visão inicial ainda inclui os lançamentos para compatibilidade. Para múltiplos estudantes seriam necessários autenticação, isolamento por usuário e revisão do modelo de persistência.
