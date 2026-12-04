# EventMaster — Documentação do Back-end

## 1. Apresentação

O EventMaster é um sistema acadêmico de gerenciamento de
eventos desenvolvido para a disciplina de Tópicos III.

A aplicação permite gerenciar eventos, categorias, locais,
palestrantes, lotes de ingressos, inscrições, ingressos,
check-ins e certificados de participação.

## 2. Tecnologias

- C#
- .NET 10
- ASP.NET Core
- Entity Framework Core
- SQL Server / LocalDB
- JWT Bearer Authentication
- Swagger / OpenAPI
- QRCoder
- ViaCEP
- Git e GitHub

## 3. Arquitetura

A solução possui três projetos:

### EventMaster.Domain

Localizado na pasta EventMaster.Doamin.

Responsável pelas entidades, enums, validações e regras
de negócio do domínio.

### EventMaster.Data

Responsável pelo DbContext, persistência dos dados,
migrations e seeds.

### EventMaster.Web

Responsável pelos controllers, DTOs, serviços,
autenticação, autorização, documentação da API e
disponibilização dos arquivos estáticos do front-end.

## 4. Pré-requisitos

- SDK .NET 10
- Visual Studio com suporte ao .NET 10
- SQL Server LocalDB ou SQL Server configurado
- Git
- Conexão com a internet para consulta ao ViaCEP

## 5. Configuração

Clone o repositório:

    git clone https://github.com/CauaCoelho/EventMasterTopicosIII.git

Acesse a pasta:

    cd EventMasterTopicosIII

Restaure as dependências:

    dotnet restore

Gere a chave JWT aleatória conforme o comando completo do README; não use uma chave literal de exemplo.

Configure as senhas das contas acadêmicas:

    dotnet user-secrets set "Seed:SenhaAdministrador" "admin123" --project EventMaster.Web

    dotnet user-secrets set "Seed:SenhaOrganizador" "123456" --project EventMaster.Web

    dotnet user-secrets set "Seed:SenhaParticipante" "ParticipanteDemo@2026!" --project EventMaster.Web

As senhas apresentadas são destinadas exclusivamente
à demonstração acadêmica em ambiente local.

Os User Secrets não devem ser versionados.

## 6. Banco de dados

A configuração padrão utiliza SQL Server LocalDB,
com o banco EventMaster.

O perfil HTTPS em `EventMaster.Web/Properties/launchSettings.json` usa `EventMasterFrontTeste` e sua variável `ConnectionStrings__DefaultConnection` prevalece sobre User Secrets. Para usar outro banco, remova essa variável do perfil local e configure User Secrets conforme o README.

Para criar um ambiente separado de demonstração:

    dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=EventMasterDemo;Integrated Security=True" --project EventMaster.Web

Em ambiente Development, a aplicação executa as
migrations pendentes automaticamente.

Não é necessário criar migrations adicionais para
executar a estrutura já versionada.

## 7. Execução

Compile a solução:

    dotnet build

Execute o projeto Web:

    dotnet run --project EventMaster.Web --launch-profile https

O perfil HTTPS está configurado para:

    https://localhost:7260

Swagger:

    https://localhost:7260/swagger

Caso necessário, confie no certificado HTTPS local:

    dotnet dev-certs https --trust

## 8. Seed de demonstração

O UsuarioSeed cria as contas iniciais de administrador
e organizador.

O DemonstracaoSeed cria:

- 3 participantes com usuários vinculados;
- 2 categorias;
- 2 locais de eventos;
- 3 palestrantes;
- 2 eventos;
- 2 lotes gratuitos;
- 3 associações entre eventos e palestrantes.

Os registros existentes são reutilizados para evitar
duplicações em novas inicializações.

As datas dos eventos são definidas na primeira criação.

O evento principal começa uma hora após a criação.
O evento secundário começa sete dias depois.

O seed não altera automaticamente as datas de eventos
existentes e não redefine senhas de usuários existentes.

Para repetir o fluxo completo de demonstração, utilize
um banco acadêmico novo ou prepare outro evento com
datas válidas.

## 9. Credenciais de demonstração

| Perfil | E-mail | Senha sugerida |
|---|---|---|
| Administrador | admin@eventmaster.com | admin123 |
| Organizador | organizador@eventmaster.com | 123456 |
| Participante | ana.demo@eventmaster.com | ParticipanteDemo@2026! |
| Participante | bruno.demo@eventmaster.com | ParticipanteDemo@2026! |
| Participante | carla.demo@eventmaster.com | ParticipanteDemo@2026! |

As senhas efetivas dependem dos User Secrets utilizados
na primeira criação das contas.

## 10. Autenticação e autorização

A aplicação utiliza autenticação JWT Bearer.

Perfis:

- Administrador;
- Organizador;
- Participante.

O login retorna um token utilizado nas operações
autenticadas.

O servidor verifica o usuário, sua situação ativa e
seu perfil.

O organizador somente pode gerenciar os eventos
para os quais possui autorização.

O participante somente pode consultar seus próprios
ingressos, inscrições e certificados.

## 11. Operações públicas

| Método | Rota |
|---|---|
| GET | /api/Eventos |
| GET | /api/Eventos/{id} |
| GET | /api/CategoriasEvento |
| GET | /api/LocaisEvento |
| GET | /api/LotesIngresso/evento/{eventoId} |
| GET | /api/Certificados/validar/{codigo} |

## 12. Operações autenticadas

| Método | Rota |
|---|---|
| GET | /api/Eventos/meus |
| POST | /api/Eventos |
| PUT / DELETE | /api/Eventos/{id} |
| PATCH | /api/Eventos/{id}/cancelar |
| PATCH | /api/Eventos/{id}/encerrar |
| GET | /api/Indicadores |
| PUT / DELETE | /api/LotesIngresso/{id} |
| PATCH | /api/LotesIngresso/{id}/desativar |
| PATCH | /api/Eventos/{id}/publicar |
| POST | /api/LotesIngresso |
| POST | /api/Inscricoes |
| GET | /api/Inscricoes/minhas |
| GET | /api/Ingressos/meus |
| GET | /api/Ingressos/{id}/qrcode |
| POST | /api/CheckIn |
| POST | /api/Certificados |
| GET | /api/Certificados/meus |
| GET | /api/Cep/{cep} |

Eventos, lotes, programação e check-in são restritos a administrador/organizador, com verificação de propriedade para organizadores. Inscrição e emissão de certificado são operações do participante. ViaCEP e CRUD de organizadores são administrativos. Indicadores são administrativos ou do organizador, com escopo por proprietário.

A documentação completa das operações está disponível
no Swagger.

## 13. Regras de negócio

- Eventos possuem capacidade máxima.
- Lotes possuem quantidade e período de venda.
- A publicação exige lote ativo com disponibilidade.
- Inscrições exigem evento publicado e lote disponível.
- Inscrições duplicadas são bloqueadas.
- O ingresso possui código individual.
- O QR Code representa o código do ingresso.
- O check-in exige ingresso válido.
- O check-in pode ocorrer até duas horas antes do evento
  e durante seu período de realização.
- Um ingresso utilizado não permite uma segunda entrada.
- Certificados exigem presença confirmada.
- Cada check-in permite apenas um certificado.
- Certificados podem ser consultados publicamente
  pelo código de validação.

- Edição de evento somente em rascunho; capacidade limitada pelo local e pelos lotes.
- Lotes gratuitos, com período válido e término de vendas até o início do evento.
- Exclusão segura bloqueia registros com histórico relevante; cancelamento preserva histórico, cancela inscrições/ingressos e desativa lotes quando permitido.
- Encerramento manual após o fim do evento, desativando lotes.
- Cadastro administrativo de organizador pode criar conta vinculada; exclusão de conta vinculada é bloqueada.
- Operações críticas de inscrição, check-in e certificado usam transações e restrições de unicidade.

### Interface e indicadores

`GET /api/Indicadores` retorna `eventos`, `publicados`, `inscricoesConfirmadas`, `presencas` e `certificados`. O catálogo consulta eventos, categorias e locais públicos e aplica filtros e paginação no navegador (`catalogo-final.js`). A impressão de certificado utiliza a consulta pública de validação em `certificado.html`.

## 14. Integração externa

O EventMaster utiliza a API gratuita ViaCEP para
consultar endereços.

Endpoint interno:

    GET /api/Cep/{cep}

A comunicação é realizada no servidor por HttpClient
registrado por injeção de dependência.

A integração utiliza DTOs próprios e tratamento de:

- CEP inválido;
- CEP inexistente;
- Falha de comunicação;
- Resposta externa inválida;
- Tempo limite excedido.

Os dados retornados são destinados ao preenchimento
do formulário de cadastro de locais de eventos.

A integração com a interface deve ser demonstrada
durante a validação final.

## 15. Relacionamentos

Exemplos de relacionamentos 1:1:

- Inscrição e Ingresso;
- Ingresso e CheckIn;
- CheckIn e Certificado.

Exemplos de relacionamentos 1:N:

- Organizador e Eventos;
- CategoriaEvento e Eventos;
- LocalEvento e Eventos;
- LoteIngresso e Inscrições.

Exemplo de relacionamento N:N:

- Eventos e Palestrantes, por meio da entidade
  EventoPalestrante.

## 16. Limitações da versão atual

O fluxo de inscrições está disponível para lotes
gratuitos.

As entidades Pagamento, AvaliacaoEvento, FavoritoEvento
e Notificacao possuem estrutura de domínio e
persistência, mas não possuem fluxos completos na API.

A aplicação está direcionada à demonstração acadêmica
em ambiente de desenvolvimento.

## 17. Testes e versionamento

Consulte [validação](VALIDACAO-INTERFACE.md) e [demonstração](DEMONSTRACAO.md). O script `scripts/Testar-Aceite.ps1` deve ser executado em PowerShell 7 com a aplicação em execução. O histórico e as contribuições estão no README. A integração final foi desenvolvida na branch `fix/validacao-integrada`; o hash de entrega deve ser informado após a consolidação final.
