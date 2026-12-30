# 008 • Política de XP e auditoria

- Ler Xp por configuração da API na inicialização. Padrões de 100 por módulo, 100 por revisão e 50 de penalidade. Aceitar inteiros de 1 a 10.000, rejeitar valores inválidos antes de abrir o banco.
- Com 125, 40 e 15, aprovar um módulo e revisar em outro dia concede 165. Uma falta desconta 15, limitada ao saldo. Reabrir no mesmo dia não cobra de novo. Preservar lançamentos já gravados.
- Mostrar os valores da API na trilha e no perfil e o crédito efetivo após aprovação. Erro no questionário não concede XP.
- Entidades editáveis de usuário, ofensiva, catálogo e rascunhos recebem CreatedAt e UpdatedAt UTC na inclusão pelo EF. Somente UpdatedAt muda na edição. Leituras preservam ambos. Datas locais de estudo e eventos históricos permanecem intactos.
- Migrar banco relacional anterior com rascunhos. Preservar textos e Updated, manter datas desconhecidas nulas. Validar em LocalDB descartável e conferir o modelo EF.
- A configuração é do servidor. A tela administrativa pertence à sprint 03.
