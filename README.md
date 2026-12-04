# EventMasterTopicosIII
Atividade relacionada à matéria de Tópicos III


Markdown  
\# EventMaster — Sistema de Gestão de Eventos e Ingressos

Aplicação web e API RESTful desenvolvida para a disciplina de **\*\*Tópicos III\*\*** (\`EventMasterTopicosIII\`), voltada ao gerenciamento completo do ciclo de vida de eventos, lotes de ingressos, inscrições, check-in com QR Code e emissão/validação pública de certificados.

Repositório oficial: \[https\://github.com/CauaCoelho/EventMasterTopicosIII\](https\://github.com/CauaCoelho/EventMasterTopicosIII)

\---

\#\# Arquitetura da Solução

A solução está organizada em três projetos principais:

\* **\*\*\`EventMaster.Domain\`\*\*** (\`EventMaster.Doamin/EventMaster.Domain.csproj\`): Entidades de domínio, validações de negócio e enumerações (\`PerfilUsuario\`, \`StatusEvento\`, \`StatusInscricao\`, \`StatusIngresso\`).  
\* **\*\*\`EventMaster.Data\`\*\*** (\`EventMaster.Data/EventMaster.Data.csproj\`): Contexto do Entity Framework Core (\`EventMasterDbContext\`), mapeamentos relacionais, migrations (\`AddUsuarios\`, \`AddInscricoesIngressosCheckInCertificados\`, \`AddPagamentosAvaliacoesFavoritosNotificacoes\`) e inicializadores de dados (\`UsuarioSeed\` e \`DemonstracaoSeed\`).  
\* **\*\*\`EventMaster.Web\`\*\*** (\`EventMaster.Web/EventMaster.Web.csproj\`): API RESTful em ASP.NET Core, autenticação e autorização via JWT Bearer, geração de QR Code em PNG (\`QRCoder\`), integração com a API externa **\*\*ViaCEP\*\***, documentação Swagger e páginas estáticas da interface (\`wwwroot\`).

\---

\#\# Versão do SDK e Pré-requisitos

\* **\*\*.NET SDK:\*\*** \`10.0\` (\`TargetFramework: net10.0\`)  
\* **\*\*Banco de Dados:\*\*** SQL Server / SQL Server Express LocalDB (\`(localdb)\\MSSQLLocalDB\`)  
\* **\*\*Principais Pacotes NuGet:\*\***  
  \* \`Microsoft.EntityFrameworkCore.SqlServer\`, \`Design\` e \`Tools\` (\`10.0.5\`)  
  \* \`Microsoft.AspNetCore.Authentication.JwtBearer\` (\`10.0.5\`)  
  \* \`Swashbuckle.AspNetCore\` (\`10.0.0\`)  
  \* \`QRCoder\` (\`1.9.0\`)  
\* **\*\*Ferramentas e requisitos adicionais:\*\***  
  \* CLI \`dotnet-ef\` (\`dotnet tool install \--global dotnet-ef\`) para comandos manuais de migration.  
  \* Acesso à internet para consultas de endereço via **\*\*ViaCEP\*\***.

\---

\#\# Configuração Local do SQL Server e User Secrets

\#\#\# 1\. Banco de Dados (SQL Server LocalDB)

A string de conexão padrão está configurada em \`EventMaster.Web/appsettings.json\`:

\`\`\`json  
"ConnectionStrings": {  
  "DefaultConnection": "Data Source=(localdb)\\\\MSSQLLocalDB;Initial Catalog=EventMaster;Integrated Security=True"  
}

Verifique se a instância MSSQLLocalDB está em execução antes de iniciar o sistema:

Bash  
sqllocaldb info  
sqllocaldb start MSSQLLocalDB

Caso utilize outra instância do SQL Server (Express, Developer ou Docker), sobrescreva ConnectionStrings:DefaultConnection em EventMaster.Web/appsettings.Development.json ou via *User Secrets*.

### **2\. Configuração de User Secrets (Obrigatório)**

O projeto EventMaster.Web (UserSecretsId: 9d9c0380-b9eb-47aa-b376-33b109d38eb9) exige que a chave de assinatura JWT (Jwt:Key, com **no mínimo 32 bytes**) e as senhas dos usuários de demonstração estejam definidas antes da inicialização:

Bash  
dotnet user-secrets set "Jwt:Key" "ChaveSecretaEventMasterTopicosIII\_Minimo32Bytes\!" \--project EventMaster.Web  
dotnet user-secrets set "Seed:SenhaAdministrador" "Admin@123456" \--project EventMaster.Web  
dotnet user-secrets set "Seed:SenhaOrganizador" "Org@123456" \--project EventMaster.Web  
dotnet user-secrets set "Seed:SenhaParticipante" "Part@123456" \--project EventMaster.Web

Os demais parâmetros JWT já constam em EventMaster.Web/appsettings.json:

* Jwt:Issuer: EventMaster  
* Jwt:Audience: EventMasterClient  
* Jwt:ExpiresInMinutes: 60

## **Comandos para Restaurar, Aplicar Migrations e Iniciar**

Execute os comandos abaixo a partir da raiz do repositório:

> 1. **Restaurar dependências:**  
>    Bash  
>    dotnet restore

> 2. **Compilar a solução:**  
>    Bash  
>    dotnet build

> 3. **Aplicar migrations no SQL Server:***(Em modo Development, o Program.cs executa await context.Database.MigrateAsync() e os seeds automaticamente ao subir a aplicação. Para aplicar manualmente antes de rodar, execute:)*  
>    Bash  
>    dotnet ef database update \--project EventMaster.Data \--startup-project EventMaster.Web

> 4. **Iniciar a aplicação (EventMaster.Web):**  
>    Bash  
>    dotnet run \--project EventMaster.Web

## **URLs da Interface e do Swagger**

Considerando o endereço HTTP padrão configurado no projeto (http\://localhost:5253 — caso utilize HTTPS, verifique a porta correspondente em EventMaster.Web/Properties/launchSettings.json):

* **Documentação Interativa (Swagger UI):** http\://localhost:5253/swagger  
* **Interface Web — Catálogo Público (Home):** http\://localhost:5253/ ou http\://localhost:5253/catalogo  
* **Interface Web — Detalhes do Evento:** http\://localhost:5253/eventos/{id}  
* **Interface Web — Login:** http\://localhost:5253/login  
* **Interface Web — Acesso Administrativo:** http\://localhost:5253/acesso-administrativo  
* **Interface Web — Painel do Participante:** http\://localhost:5253/participante  
* **Interface Web — Painel do Organizador:** http\://localhost:5253/organizador  
* **Interface Web — Painel Administrativo:** http\://localhost:5253/administrativo

## **Perfis de Demonstração e Dados de Teste**

Ao iniciar em Development com as senhas configuradas nos *User Secrets*, as classes UsuarioSeed e DemonstracaoSeed populam automaticamente o banco EventMaster com os perfis de demonstração e dados iniciais:

| Perfil (PerfilUsuario) | E-mail de Demonstração | Chave da Senha (User Secrets) | Permissões e Escopo |
| :---- | :---- | :---- | :---- |
| **Administrador** | *(constante definida em UsuarioSeed.cs)* | Seed:SenhaAdministrador | Gestão global de categorias, locais, organizadores, palestrantes, consulta de CEP (ViaCEP), eventos, check-in e relatórios. |
| **Organizador** | *(constante definida em UsuarioSeed.cs)* | Seed:SenhaOrganizador | Criação e publicação dos próprios eventos, vinculação de palestrantes, gestão de lotes de ingressos, listagem de inscritos e check-in. |
| **Participante** | *(constante definida em DemonstracaoSeed.cs)* | Seed:SenhaParticipante | Inscrição em eventos publicados (lotes gratuitos), visualização de ingressos, geração de QR Code PNG e emissão de certificados. |

### **Massa de Dados Semeada e Regras de Negócio**

* **Dados iniciais:** Categorias de evento, locais com capacidade definida, organizador padrão, palestrantes e eventos criados pelo DemonstracaoSeed.  
* **Auto-cadastro de participante:** Novos participantes podem se cadastrar livremente via POST /api/Autenticacao/cadastro (enviando nome, email, telefone, cpf e senha), criando registros vinculados em Participantes e Usuarios.  
* **Regras de negócio relevantes para testes:**  
  * A publicação de um evento (PATCH /api/Eventos/{id}/publicar) exige pelo menos um lote ativo com ingressos disponíveis e DataFim anterior à DataInicio do evento.  
  * Inscrições (POST /api/Inscricoes) aceitam apenas **lotes gratuitos (preco \== 0\)**, gerando automaticamente o Ingresso vinculado em transação Serializable.  
  * O check-in (POST /api/CheckIn) só é permitido entre **2 horas antes do início do evento e o horário de encerramento** (DataInicio \- 2h até DataFim).

## **Serviço Externo Integrado**

* **Serviço:** **ViaCEP** (consulta gratuita de endereços por CEP do Brasil).  
* **Documentação Oficial:** [https\://viacep.com.br/](https://viacep.com.br/)  
* **Implementação no Projeto:** Integrado via HttpClient tipado em EventMaster.Web/Services/CepService.cs (GET https\://viacep.com.br/ws/{cep}/json/, timeout de 10 segundos e tratamento para CEP inválido, inexistente ou indisponibilidade do serviço) e exposto em GET /api/Cep/{cep} (acesso restrito ao perfil Administrador).

## **Exemplos de Requisições**

### **1\. Requisição Pública (Sem Autenticação)**

Consulta a lista de eventos públicos (StatusEvento.Publicado):

Bash  
curl \-X GET "http\://localhost:5253/api/Eventos" \\  
  \-H "Accept: application/json"

**Exemplo de resposta (200 OK):**

JSON  
\[  
  {  
    "id": 1,  
    "nome": "Conferência de Tecnologia EventMaster",  
    "descricao": "Evento de demonstração com palestras e workshops.",  
    "dataInicio": "2026-12-10T09:00:00",  
    "dataFim": "2026-12-10T18:00:00",  
    "capacidade": 200,  
    "organizadorId": 1,  
    "localEventoId": 1,  
    "categoriaEventoId": 1,  
    "status": 1  
  }  
\]

*(Outro endpoint público disponível é a validação de autenticidade de certificados: GET http\://localhost:5253/api/Certificados/validar/{codigoHex48}.)*

### **2\. Requisição Autenticada (Com Token JWT Bearer)**

> 1. Realize o login para obter o token JWT:

Bash  
curl \-X POST "http\://localhost:5253/api/Autenticacao/login" \\  
  \-H "Content-Type: application/json" \\  
  \-d '{  
    "email": "participante@exemplo.com",  
    "senha": "Part@123456"  
  }'

> 2. Utilize o token retornado no cabeçalho Authorization: Bearer \<TOKEN\> para efetuar uma inscrição (POST /api/Inscricoes):

Bash  
curl \-X POST "http\://localhost:5253/api/Inscricoes" \\  
  \-H "Content-Type: application/json" \\  
  \-H "Authorization: Bearer SEU\_TOKEN\_JWT\_AQUI" \\  
  \-d '{  
    "eventoId": 1,  
    "loteIngressoId": 1  
  }'

**Exemplo de resposta (201 Created):**

JSON  
{  
  "id": 1,  
  "dataInscricao": "2026-12-03T22:45:00",  
  "status": 1,  
  "participanteId": 1,  
  "nomeParticipante": "Participante Demonstração",  
  "eventoId": 1,  
  "nomeEvento": "Conferência de Tecnologia EventMaster",  
  "loteIngressoId": 1,  
  "nomeLote": "Lote Gratuito",  
  "preco": 0,  
  "ingresso": {  
    "id": 1,  
    "codigo": "A1B2C3D4E5F6",  
    "dataEmissao": "2026-12-03T22:45:00",  
    "status": 1,  
    "inscricaoId": 1,  
    "eventoId": 1,  
    "nomeEvento": "Conferência de Tecnologia EventMaster",  
    "checkInRealizado": false  
  }  
}

## **Roteiro de Aceite**

> 1. **Inicialização e Migrations:**  
   * Configure os *User Secrets* e inicie a aplicação (dotnet run \--project EventMaster.Web).  
   * Acesse http\://localhost:5253/swagger e verifique a disponibilidade dos endpoints e a criação automática do banco EventMaster com os dados de seed.  
> 2. **Cadastro e Login de Participante:**  
   * Envie POST /api/Autenticacao/cadastro com nome, email, telefone, cpf válido e senha (201 Created).  
   * Autentique-se em POST /api/Autenticacao/login e copie o token JWT.  
> 3. **Administração e Integração ViaCEP:**  
   * Faça login como Administrador.  
   * Consulte um CEP válido em GET /api/Cep/01001000 (200 OK com dados retornados pelo ViaCEP) e um CEP inexistente em GET /api/Cep/00000000 (404 Not Found).  
   * Cadastre categoria (POST /api/CategoriasEvento), local (POST /api/LocaisEvento) e palestrante (POST /api/Palestrantes).  
> 4. **Criação, Programação, Lotes e Publicação de Evento (Organizador):**  
   * Faça login como Organizador.  
   * Crie um evento em rascunho (POST /api/Eventos) respeitando a capacidade máxima do local.  
   * Associe um palestrante (POST /api/EventoPalestrantes) dentro do período do evento.  
   * Crie um lote gratuito (POST /api/LotesIngresso com preco: 0\) encerrando antes do início do evento.  
   * Publique o evento (PATCH /api/Eventos/{id}/publicar) e confirme sua exibição em GET /api/Eventos e /catalogo.  
> 5. **Inscrição e Geração de QR Code (Participante):**  
   * Autenticado como Participante, realize a inscrição (POST /api/Inscricoes).  
   * Tente inscrever o mesmo participante novamente no mesmo evento e confirme o bloqueio (409 Conflict).  
   * Consulte o ingresso em GET /api/Ingressos/meus e gere o QR Code PNG em GET /api/Ingressos/{id}/qrcode.  
> 6. **Check-in no Evento (Organizador/Administrador):**  
   * Para um evento dentro da janela de check-in (DataInicio \- 2h até DataFim), envie POST /api/CheckIn com eventoId e o codigo do ingresso (201 Created).  
   * Tente repetir o check-in com o mesmo código para validar o bloqueio de duplicidade (409 Conflict).  
> 7. **Emissão e Validação Pública de Certificado:**  
   * Como Participante, emita o certificado via POST /api/Certificados informando o eventoId com presença confirmada.  
   * Utilize o codigoValidacao (48 caracteres hexadecimais) em GET /api/Certificados/validar/{codigoValidacao} **sem autenticação**, validando o retorno "valido": true.

## **Autoria, Contribuições por Integrante e Programação em Par**

O projeto foi desenvolvido de forma colaborativa por **Cauã Coelho** e **Kauan Batista**, com autoria identificável no histórico do repositório e sessões de programação em par registradas via Co-authored-by.

### **Relação de Funcionalidades por Integrante**

| Integrante | Funcionalidades e Módulos Implementados | Commits / Pull Requests |
| :---- | :---- | :---- |
| **Cauã Coelho** (@CauaCoelho) | • **Entidades, front-end, consumo da API, documentação:** Modelagem das entidades, Integração das telas de usuário, organizador e administrador. | Commit 4e77985 Commit 31fdcec Commit ce43328 Commit 9b93544 Commit 873e72e Commit 2c6fb84 Commit 32d207e Commit 50274ab Commit 2661a13 Commit 0712420  |
| **Kauan Batista** (@KauanBS-art) | • **Domínio, Persistência e Seeds (EventMaster.Domain / EventMaster.Data):** Modelagem das entidades, regras de domínio, enumerações, EventMasterDbContext, migrations (AddUsuarios, AddInscricoesIngressosCheckInCertificados, AddPagamentosAvaliacoesFavoritosNotificacoes) e seeds (UsuarioSeed, DemonstracaoSeed). | Commit cda8f5e Commit a34c1ac Commit a34c1ac Commit ca56c5d Commit d853c02 Commit 6ea67c7 Commit d1f0812 Commit 2528f0e Commit 20b5f02 Commit 4c00dda Commit 86d9956 Commit 9609536 Commit 4d5c2a8 Commit 9113b4a Commit 6a2c342 Commit 413da92 Commit 6a16c46 Commit 4e77985 Commit fa74c25 Commit 3ab423d Commit 61126a9  |

• **Autenticação, Autorização e Cadastros Administrativos:** AutenticacaoController, TokenService, UsuarioAtualService, configuração JWT Bearer em Program.cs, CategoriasEventoController, LocaisEventoController, OrganizadoresController e PalestrantesController.

• **Integração Externa ViaCEP:** CepService e CepController (GET /api/Cep/{cep}). \| Commit 9113b4a \|  
\| **Kauan Batista** \| • **Gestão de Eventos, Lotes e Programação:** EventosController (ciclo de vida rascunho/publicação, validações de capacidade/datas e exclusão em cascata), LotesIngressoController e EventoPalestrantesController.

• **Inscrições, Ingressos e QR Code:** InscricoesController, InscricaoService (controle de concorrência com IsolationLevel.Serializable) e IngressosController (geração de QR Code PNG com QRCoder).

• **Check-in, Certificados e Roteamento de Páginas:** CheckInController, CertificadosController, CertificadoService (emissão condicionada à presença e validação pública por código hexadecimal de 48 caracteres) e PaginasController. \| \<inserir-hashes-de-commits / PRs\> \|

### **Registro de Programação em Par (Coautoria)**

As entregas críticas de concorrência, segurança e integração entre frontend e API foram desenvolvidas em programação em par (Co-authored-by):

| Sessão / Funcionalidade | Participação de Cauã Coelho | Participação de Kauan Batista | Commits / PRs com Coautoria |
| :---- | :---- | :---- | :---- |
| **Fluxo Transacional de Inscrição, Ingresso e QR Code** (InscricaoService e IngressosController) | Estruturação do isolamento transacional (IsolationLevel.Serializable), tratamento de exceções de concorrência do SQL Server (2601, 2627, 1205\) e validação de integridade entre usuário, participante e lote. | Implementação das regras de negócio da inscrição, emissão automática do ingresso vinculado e geração da imagem PNG do QR Code via QRCoder. | Commit 4e77985  |
| **Fluxo de Check-in e Emissão/Validação de Certificados** (CheckInController, CertificadosController e CertificadoService) | Definição das políticas de autorização por perfil (Organizador, Administrador, Participante), validação de permissão por evento (PodeGerenciarEventoAsync) e configuração da rota pública de verificação. | Implementação da janela temporal de check-in (DataInicio \- 2h até DataFim), bloqueio de reuso de ingresso e regras de emissão/validação do código hexadecimal de 48 caracteres do certificado. | Commit 3ab423d  |
| **Integração da Interface Web (wwwroot) com a API JWT** (PaginasController e telas HTML/JS) | Configuração da validação contínua do token no evento OnTokenValidated (Program.cs), redirecionamento de rotas em PaginasController e tratamento de respostas HTTP de autenticação/autorização. | Integração das telas de catálogo, detalhes do evento e painéis (participante.html, organizador.html, administrativo.html) com os endpoints REST e envio do cabeçalho Authorization: Bearer. | Commit 31fdcec  |

