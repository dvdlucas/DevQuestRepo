# ADR 003 • Apps coordenam e Services decidem

Aceita. As rotas e as tabelas da ADR 002 continuam válidas. A separação é testada em AppBoundaryTests.

- Controller recebe HTTP e chama a interface App.
- App recebe o request, executa FluentValidation, define a fronteira da transação e devolve a resposta. Consultas sem escrita, como HistoryAsync, dispensam a transação explícita.
- Service carrega os dados via contratos dos repositories, consulta o relógio, verifica as condições do caso de uso e altera as entidades. Journey protege as invariantes de saldo, progressão e ofensiva. Na prática, a Service verifica acesso e decide entre criar e editar cada rascunho.
- Repository carrega e registra entidades, aplica locks e vincula chaves geradas. O EF acompanha as entidades carregadas no mesmo escopo da requisição. A UnitOfWork confirma a transação ou descarta as alterações em caso de erro.

O método GetAsync da jornada abre uma transação porque pode lançar penalidades. O primeiro SaveChangesAsync do resgate obtém a chave do débito. O commit permanece sob controle da unidade de trabalho. Evite chamar os métodos de escrita das Services fora desse escopo.

Exemplo para manutenção: se mudar a condição de acesso ao editor, procure PracticeService.LoadAvailableAsync. Se mudar o limite de tamanho do request, procure SaveDraftValidator. Se mudar a consulta SQL, procure DraftRepository.
