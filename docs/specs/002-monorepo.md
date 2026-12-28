# 002 • Migração para monorepo
Preservar IDs, URLs, gabaritos, XP, histórico e versão do protótipo. Um banco vazio deve iniciar em zero. Uma linha existente deve permanecer intacta na adoção das migrations.
- Uma prova parcial não gera XP. Duas gravações com a mesma versão só podem conceder uma aprovação.
- O domínio compila isolado. A aplicação desconhece SQL e HTTP. O frontend consome somente contratos públicos.
- Uma URL de aula bloqueada não deve fornecer a prova. Recarregar uma rota válida deve funcionar.
- CI executa build, lint e testes. Credenciais, dados pessoais, dependências e builds ficam fora do Git.
