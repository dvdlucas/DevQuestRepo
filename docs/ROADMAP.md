# DevQuest • Plano de evolução

O objetivo é transformar de duas a três horas de estudo por dia em prática verificável para entrevistas. O programa começa com nove dias de conteúdo. A evolução do produto se organiza em cinco fases temáticas e onze sprints de entrega. A ordem das sprints considera dependências entre as fases.

**Estado atual** · Fase 1 concluída. A Sprint 02 inclui edição, publicação e seleção da trilha ativa. A trilha inicial, os questionários, o extrato, a loja, o editor de SOLID e as entrevistas escritas já existem. O servidor usa SQL Server, EF Core, Dapper e FluentValidation. O produto ainda é individual e local.

## Sequência de entregas

| Sprint | Fase | Entrega demonstrável | Depende de |
| --- | --- | --- | --- |
| 01 | 1 | Configuração, OpenAPI, falhas padronizadas, logs e base de testes | Projeto atual |
| 02 | 2 | Criar e editar trilhas, módulos, conteúdos e exercícios pela interface | 01 |
| 03 | 4 | Administrar recompensas e parâmetros de XP | 01, 02 |
| 04 | 2 | Medir tempo real em sessões pausáveis | 02 |
| 05 | 2 | Sortear questões e analisar erros por assunto | 02 |
| 06 | 2 | Flashcards e fila diária de revisão | 04, 05 |
| 07 | 4 | Níveis, conquistas, ofensiva e desafios finais | 03, 05, 06 |
| 08 | 5 | Dashboard com calendário, horas e domínio por tecnologia | 04 a 07 |
| 09 | 3 | Feedback de IA para respostas escritas e geração de trilhas em rascunho | 02, 05 |
| 10 | 3 | Entrevista simulada, revisão de código e indicadores de evolução | 08, 09 |
| 11 | Transversal | Identidade, isolamento de dados, Docker e publicação | Validação das fases anteriores |

A Sprint 01 começa pela [especificação 006](specs/006-fase-1-api.md). As demais iniciativas são propostas. Custos, intervalos e metas abaixo são valores iniciais para experimentação.

## Fase 1 • Consolidar a arquitetura

**Meta** · Trocar configurações sem recompilar, rastrear problemas e proteger o comportamento existente.

| Item | Critério de aceite |
| --- | --- |
| Conexão | Ler DefaultConnection da configuração, preservar DEVQUEST_SQL e impedir início sem valor. |
| Swagger e OpenAPI | Expor os contratos v1 e erros no ambiente de desenvolvimento. Validar a ausência da documentação em produção. |
| Result Pattern | Devolver resultados tipados para recusas esperadas, como saldo insuficiente. Mapear códigos no HTTP sem mudar os contratos do Angular. |
| Tratamento global | Unificar erros do MVC, da validação e do domínio. Exceções inesperadas retornam mensagem segura e identificador de rastreio. |
| Serilog | Associar duração, rota, método e status ao mesmo traceId da resposta de erro. Evitar dados pessoais e segredos nos eventos. |
| Parâmetros de XP | Configurar créditos de aprovação e revisão e penalidade diária. Validar limites, preservar lançamentos antigos e exibir valores reais no Angular. |
| Auditoria | Definir CreatedAt e UpdatedAt em UTC nas entidades editáveis. Preservar o dia local da ofensiva. Não inventar datas históricas desconhecidas. |
| Regressão | Cobrir validação, concorrência, atualização parcial de rascunhos, rollback e compatibilidade das rotas. |

**Ordem interna** · Primeiro configuração, documentação e diagnóstico. A segunda entrega implementou Result para as recusas da jornada e das práticas. A terceira entrega trouxe a política de XP e a auditoria. A tela administrativa de XP está prevista para a Sprint 03. [Decisão técnica da primeira entrega](decisions/004-api-operacao.md).

### Progresso da Sprint 01

- [x] Conexão por configuração e compatibilidade com DEVQUEST_SQL.
- [x] Swagger UI e OpenAPI v1 restritos ao desenvolvimento.
- [x] Logs estruturados no console com Serilog.
- [x] Formato comum para erros de validação, conflitos e falhas internas.
- [x] Seis testes de contrato, incluindo os ambientes Development e Production. A primeira entrega passou nos 40 testes do backend, com 23 unitários, 8 de arquitetura e 9 de integração.
- [x] [Result Pattern para recusas esperadas](decisions/005-result.md), com rollback e compatibilidade HTTP. A [especificação 007](specs/007-result.md) foi validada com 24 testes unitários, 8 de arquitetura e 9 de integração.
- [x] [Política configurável de XP](decisions/006-xp-auditoria.md) com valores exibidos no Angular.
- [x] Auditoria temporal e migration para os registros editáveis. A [especificação 008](specs/008-xp-auditoria.md) passou em 28 testes unitários, 8 de arquitetura e 10 de integração.

## Fase 2 • Melhorar a aprendizagem

**Meta** · Permitir que o estudante acrescente conteúdos, pratique e revise os pontos em que mais erra.

### Gestão da trilha • Sprint 02

- [x] Publicar versões imutáveis, trocar a trilha ativa e gravar tentativas por módulo publicado. [Especificação 010](specs/010-publicar-trilhas.md)
- Arquivar versões publicadas e configurar critérios automáticos para novos exercícios seguem pendentes.

- [x] Editor de rascunhos com dias, módulos, links, prática, entrevista, ordenação e arquivamento. [Especificação 009](specs/009-rascunhos.md)

- Cadastrar, editar, ordenar e arquivar planos, dias, módulos, material, exercícios e critérios. Distinguir rascunho e publicação. Incluir documentação gratuita e vídeos em português brasileiro.
- Separar o identificador estável da posição na trilha. Remover a dependência de nove pares fixos no painel e na progressão. Preservar a versão do conteúdo de cada tentativa.
- **Aceite** · Publicar um décimo dia e uma trilha com quantidades diferentes de aulas sem editar código. Reordenar módulos não pode transferir a aprovação de um conteúdo para outro. Arquivar material não apaga histórico.

### Sessões e cronômetro • Sprint 04

- Iniciar, pausar, retomar e finalizar. Registrar teoria, prática e revisão separadamente. Permitir meta diária e ciclos Pomodoro opcionais.
- **Aceite** · Uma sessão com 30 minutos de teoria, 10 de pausa e 20 de prática contabiliza 50 minutos. Recarregar a página recupera a sessão. Duas abas não duplicam o tempo. Tempo estudado e aprovação ficam separados.

### Questões dinâmicas • Sprint 05

- Meta de 15 a 30 questões por módulo. Sortear de 5 a 10 por prova, sem repetição, embaralhar opções e manter a mesma seleção até o envio. Registrar erros por questão e explicar o conceito após a tentativa.
- **Aceite** · Quatro acertos em cinco mantêm o bloqueio. Cinco em cinco concedem o crédito uma vez. Não expor gabarito na consulta. Módulos antigos continuam com a prova atual até terem questões suficientes.

### Flashcards e revisão espaçada • Sprint 06

- Exibir pergunta, revelar resposta e oferecer Errei, Difícil, Bom e Fácil. Começar com intervalos de 1, 3, 7, 15, 30 e 60 dias. Erros encurtam o próximo intervalo. Separar revisão pedagógica do limite de XP por dia.
- **Aceite** · Uma carta marcada como Errei volta antes de outra marcada como Fácil. A fila prioriza atrasos, restaura o ponto de parada e evita créditos extras por repetição. Testar virada de data com relógio controlado.

## Fase 3 • Inteligência artificial

**Meta** · Produzir feedback útil e verificável com controle de dados e custos.

### Respostas escritas e geração de planos • Sprint 09

- Integrar um provedor configurável por interface. Antes do envio, mostrar quais dados sairão do ambiente local. Definir orçamento, timeout e limites de repetição. Usar respostas simuladas nos testes.
- Avaliar conhecimento técnico, clareza, exemplos, profundidade e argumentação. Para cada nota, mostrar evidência, lacuna e próximo exercício. A resposta de referência aparece depois da tentativa.
- Gerar uma trilha em rascunho a partir de cargo, prazo, disponibilidade e dificuldades. Validar links, gratuidade e idioma antes de publicar. Não alterar o plano ativo automaticamente.
- **Aceite** · Sem provedor ou em falha, o usuário continua estudando e não perde texto nem XP. Um plano de 15 dias com duas horas diárias respeita o limite de 30 horas. O usuário revisa o plano antes de adotá-lo.

### Entrevista simulada e revisão de código • Sprint 10

- Selecionar tecnologia, senioridade e duração. Gerar perguntas complementares e relatório por critério. Comparar tentativas com a mesma rubrica.
- Complementar Roslyn com comentários sobre SOLID, legibilidade, complexidade, performance, segurança e testes. Vincular cada sugestão a um trecho e oferecer dicas progressivas.
- **Aceite** · Encerrar uma entrevista preserva as respostas e permite rever os critérios. Distinguir erro do compilador de sugestão do modelo. Nunca executar código do estudante nem liberar XP com base apenas na avaliação probabilística.

## Fase 4 • Gamificação avançada

**Meta** · Recompensar consistência e permitir metas longas sem apagar o progresso conquistado.

### Loja e economia • Sprint 03

- Cadastrar recompensas, imagens, valores e metas de curto, médio e longo prazo. Exibir progresso, estimativa de dias e resgates realizados. Permitir definir bônus, penalidade e proteção da ofensiva.
- Separar XP de experiência, acumulado por conquistas e estudo, do saldo disponível para resgates. A proposta inicial aplica faltas somente ao saldo. Versionar regras e registrar o valor efetivamente aplicado.
- **Aceite** · Um usuário com 1.500 XP de experiência e 800 disponíveis resgata um lanche por 400. Mantém 1.500 de experiência e fica com 400 disponíveis. Mudar o preço amanhã não altera o resgate anterior. Sem histórico suficiente, a previsão de dias informa essa limitação.

### Níveis, conquistas e desafios • Sprint 07

| Nível | XP de experiência |
| --- | ---: |
| Aprendiz | 0 |
| Iniciante | 500 |
| Desenvolvedor | 1.500 |
| Especialista | 3.000 |
| Mestre | 6.000 |
| Arquiteto | 10.000 |
| Lenda | 20.000 |

| Conquista proposta | Condição | Bônus em XP |
| --- | --- | ---: |
| Uma semana imparável | 7 dias consecutivos | 200 |
| Disciplina de ferro | 30 dias consecutivos | 1.000 |
| Precisão absoluta | 5 provas perfeitas na primeira tentativa | 300 |
| Mão na massa | 10 desafios de código | 400 |
| Memória de elefante | 100 flashcards revisados | 250 |
| Boss Slayer | Concluir o desafio final | 500 |
| Centenário | 100 horas de estudo | 1.500 |

O desafio final reúne vários módulos em um projeto de portfólio, por exemplo uma API de pedidos com EF Core, idempotência, mensageria e testes. Definir evidências e rubrica antes da tentativa.

**Aceite** · Reprocessar o mesmo evento não repete o bônus. Um resgate não reduz o nível. A proteção de ofensiva não cria um dia fictício de estudo. O desafio final exige os critérios publicados.

## Fase 5 • Dashboard e gestão pessoal

**Meta** · Ajudar o estudante a decidir o que estudar na próxima sessão.

- Na Sprint 08, mostrar horas por semana, XP mensal, acertos por tecnologia, assuntos com mais erros, tempo médio por módulo e calendário de atividade. Permitir filtros de período e detalhamento dos números.
- Construir um mapa por tecnologia com volume de questões, acertos e data da última prática. Mostrar dados insuficientes quando faltarem observações. Recomendar revisões por atraso e dificuldade, com motivo visível.
- Na Sprint 10, acrescentar evolução de entrevistas por competência e senioridade. Não misturar notas de rubricas incompatíveis.
- **Aceite** · Conferir os totais contra sessões, tentativas e extrato. Pausas ficam fora das horas. Mostrar separadamente ganho e gasto. Uma tecnologia sem questões não recebe nota zero.

## Entrega transversal • Sprint 11

A configuração Docker existente cobre SQL Server. Antes de publicar o produto, implementar autenticação, autorização por proprietário, isolamento dos dados e configuração segura dos serviços. Preparar ambiente reproduzível para API, Angular e banco, com verificação de saúde, backup e recuperação.

**Aceite** · Dois usuários não podem ler ou modificar os dados um do outro. Um ambiente limpo inicia com instruções documentadas. Validar restauração e rollback em homologação. A publicação depende de destino e autorização explícitos.

## Como conduzir cada sprint

1. Criar uma especificação numerada em [docs/specs](specs/) com objetivo, exemplo, contraexemplo, contrato, dados afetados e critérios mensuráveis.
2. Registrar decisões relevantes em [docs/decisions](decisions/). Escrever primeiro o teste que demonstra a mudança.
3. Seguir [o fluxo das camadas](architecture/README.md). Validar SQL em base descartável e a interface em largura móvel e desktop quando aplicável.
4. Registrar o que passou, o que ficou pendente e qualquer necessidade de migração. Atualizar este plano e o README.
