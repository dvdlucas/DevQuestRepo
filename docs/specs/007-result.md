# 007 • Recusas esperadas com Result

A API preserva os DTOs e os aliases da versão 1. As Apps validam, coordenam a transação e mapeiam resultados. Services e entidades retornam falhas tipadas sem depender de HTTP.

- Com 100 XP, resgatar um prêmio de 400 retorna InsufficientBalance, sem débito, resgate nem incremento de versão. Com 400, retorna sucesso e saldo zero.
- Acesso a módulo bloqueado, revisão indisponível, alternativa inválida, versão antiga, folga já usada, prêmio inexistente e editor ausente preservam HTTP 409 com code business_rule, error e traceId.
- Uma resposta incompleta no sentido pedagógico (apenas um acerto) é uma tentativa válida. HTTP 200, tentativa gravada e nenhum XP. Um campo vazio é erro de entrada, HTTP 400.
- O limite de avaliações simultâneas preserva HTTP 429. Falhas inesperadas e cancelamentos seguem o tratamento global.
- A UnitOfWork confirma somente sucesso. Verificar que a recusa após um SaveChanges intermediário reverte SQL e limpa o rastreamento. Uma nova operação no mesmo contexto deve funcionar.
- Testar em banco descartável, sem migrations ou alterações de interface.
