# Validação da integração — versão final

Os passos abaixo são roteiro de verificação; os resultados confirmados estão na seção de evidências. Execute em Development com SQL Server e .NET 10.

1. `dotnet build`; iniciar perfil https no Visual Studio. Logout e Ctrl+F5.
2. Admin: criar categoria temporária, editar e excluir; repetir com categoria vinculada (409). Criar local com ViaCEP 01001000; consultar CEP inválido; editar e excluir local livre; bloquear local vinculado. Repetir com palestrante.
3. Admin: criar organizador com nome Teste Organizador, email organizador.validacao@eventmaster.com, telefone 63999993001 e senha de teste com 8+ caracteres. Login nessa conta deve abrir painel de organizador. Criar outro registro sem senha e excluir se livre. Conta vinculada não pode ser excluída nem ter nome/email alterados nesta operação.
4. Organizador: criar evento futuro com início em 1 hora, fim em 5 horas, capacidade 50, categoria e local existentes. Criar lote gratuito de 50 vagas usando datas sugeridas. Tentar fim após início do evento (400), fim passado (400), preço positivo via API (400). Publicar. Admin deve conseguir abrir Lotes na tabela de eventos.
5. Criar dois participantes distintos pela interface, telefone opcional. Inscrever ambos; conferir 48 vagas restantes. Repetir inscrição (409). Copiar código do primeiro ingresso; registrar check-in como organizador; repetir (409). Emitir certificado como primeiro participante, repetir (409); segundo não pode emitir (409 pela API). Validar código publicamente sem token.
6. Criar outro evento para amanhã, lote gratuito, publicar, inscrever um participante. Excluir evento/lote deve falhar (409). Cancelar antes do início e sem presença/pagamento impeditivo; verificar inscrição e ingresso cancelados, lote inativo e histórico preservado. Evento sai do catálogo.
7. Criar rascunho sem histórico e excluir; publicar outro evento vazio e excluir antes do início. Organizador não pode excluir evento de outro organizador; participante não pode acessar endpoints administrativos (403). Sem token, endpoints protegidos retornam 401.
8. SQL Server: conferir Eventos, Inscricoes, Ingressos, CheckIns, Certificados pelo Object Explorer e comparar IDs com respostas API. Não apagar banco atual.
9. Testar desktop e largura 390px; verificar console do navegador. Registrar evidências e códigos HTTP sem compartilhar JWT ou senhas reais.

## Verificações adicionais

- Catálogo: conferir eventos publicados não vencidos, busca, filtros combinados, ordenação, limpeza, paginação (mais de seis eventos) e abertura dos detalhes.
- Indicadores: conferir os cinco totais antes/depois de inscrição, check-in e certificado; verificar escopo do organizador e atualização manual.
- Encerramento: selecionar evento publicado já terminado, encerrar e conferir status e lotes inativos, preservando histórico. Antes do fim, a operação deve ser bloqueada.
- Certificado: abrir impressão e conferir nome, evento e código de validação.

## Evidências confirmadas pelos integrantes

| Verificação | Resultado informado |
|---|---|
| Compilação anterior às últimas correções de catálogo | Aprovada |
| Script automatizado de aceite | Aprovado antes do último ajuste do catálogo |
| Consulta SQL de persistência | Aprovada |
| Carregamento do catálogo após correção | Aprovado |

Demais verificações: roteiro a executar ou demonstrar; não há confirmação individual registrada. Guardar evidências reais da versão entregue.

## Preparação de demonstração
Remover a variável de conexão do perfil HTTPS local antes de usar banco LocalDB separado via user-secrets se desejar repetir seed: `dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=EventMasterDemo;Integrated Security=True" --project EventMaster.Web`. Usar nome novo a cada ensaio se necessário; manter banco original. Configurar Jwt:Key e as três senhas Seed antes de iniciar. O evento seed tem janela curta; criar evento novo pela interface antes da apresentação.

## Limitações
A revisão documental não executou .NET/SQL Server. Pagamentos, favoritos, avaliações e notificações não possuem fluxos completos. Recursos CDN dependem de internet. Encerramento persistido está implementado. Datas de evento/lote usam horário local do servidor; navegador e servidor devem estar no mesmo fuso. Não compartilhar segredos no Git.
