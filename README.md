# EventMaster — Gestão de eventos e ingressos

Projeto acadêmico de Tópicos III, cenário EventMaster. [Repositório](https://github.com/CauaCoelho/EventMasterTopicosIII).

## Arquitetura

- `EventMaster.Doamin`: projeto EventMaster.Domain, 17 entidades e regras de negócio.
- `EventMaster.Data`: EF Core, SQL Server, migrations e seeds.
- `EventMaster.Web`: ASP.NET Core 10, API REST, JWT, Swagger, ViaCEP e interface HTML/JavaScript.

## Instalação local (Windows)

Pré-requisitos: SDK .NET 10, SQL Server Express LocalDB (ou SQL Server acessível), Git, internet para ViaCEP e recursos CDN da interface. PowerShell 7 para o teste automatizado.

Na raiz do repositório, em PowerShell:

```powershell
dotnet --version
sqllocaldb start MSSQLLocalDB
dotnet restore
dotnet build
```

Configure os segredos em uma instalação nova. Não substitua a chave nem as senhas de um ambiente existente sem necessidade. As senhas abaixo são exclusivamente para demonstração local; não são credenciais de produção.

```powershell
$bytes = New-Object byte[] 64
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($bytes)
$rng.Dispose()
dotnet user-secrets set "Jwt:Key" ([Convert]::ToBase64String($bytes)) --project EventMaster.Web
dotnet user-secrets set "Seed:SenhaAdministrador" "admin123" --project EventMaster.Web
dotnet user-secrets set "Seed:SenhaOrganizador" "123456" --project EventMaster.Web
dotnet user-secrets set "Seed:SenhaParticipante" "ParticipanteDemo@2026!" --project EventMaster.Web
```

O perfil HTTPS atual de `Properties/launchSettings.json` aponta para `EventMasterFrontTeste` em LocalDB e sobrepõe a conexão padrão de `appsettings.json` (`EventMaster`). Para usar outro banco, remova apenas a variável `ConnectionStrings__DefaultConnection` do perfil local e configure a conexão em User Secrets. Não apague bancos existentes.

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=EventMasterDemo;Integrated Security=True" --project EventMaster.Web
```

Para aplicar migrations manualmente ao banco configurado em User Secrets (sem o perfil de execução), use os comandos abaixo. Para manter o banco padrão do perfil HTTPS, configure a mesma conexão em User Secrets antes do comando EF; caso contrário, o EF e a aplicação podem usar bancos distintos.

```powershell
dotnet tool install --global dotnet-ef --version 10.0.5
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet ef database update --project EventMaster.Data --startup-project EventMaster.Web
dotnet dev-certs https --trust
dotnet run --project EventMaster.Web --launch-profile https
```

Se dotnet-ef já estiver instalado, não repita a instalação. Em Development, a aplicação também aplica migrations e executa seeds na inicialização. Os seeds evitam duplicações, mas não renovam datas nem senhas de registros existentes.

## Acesso

- Catálogo: https://localhost:7260/catalogo
- Login: https://localhost:7260/login
- Swagger: https://localhost:7260/swagger/index.html
- Administrador: `admin@eventmaster.com` (senha configurada no seed)
- Organizador: `organizador@eventmaster.com` (senha configurada no seed)
- Participante: cadastro pela interface ou `ana.demo@eventmaster.com` (senha configurada no seed de participante).

## Teste de aceite

Com a aplicação em execução, em uma janela independente do PowerShell 7, na raiz:

```powershell
pwsh -File .\scripts\Testar-Aceite.ps1
```

Informe as senhas reais do administrador e organizador. O script cria dados exclusivos, testa inscrição, ingresso, check-in, segunda entrada rejeitada, certificado para presente e bloqueio para ausente, validação pública e autorização. Não apaga dados. A mensagem `Aceite concluído` indica sucesso. Para demonstrar pela interface, consulte [roteiro](docs/DEMONSTRACAO.md).

## API e integração externa

Exemplo público: `GET /api/eventos`. Outros exemplos: `GET /api/categoriasevento`, `GET /api/locaisevento`, `GET /api/certificados/validar/{codigo}`.

Exemplo autenticado (PowerShell):

```powershell
$base = 'https://localhost:7260'
$login = Invoke-RestMethod "$base/api/autenticacao/login" -Method Post -ContentType 'application/json' -Body (@{email='admin@eventmaster.com';senha=(Read-Host 'Senha')} | ConvertTo-Json)
Invoke-RestMethod "$base/api/indicadores" -Headers @{Authorization="Bearer $($login.token)"}
```

O endpoint de indicadores restringe organizadores aos próprios eventos. Sem token retorna 401; participante autenticado recebe 403.

ViaCEP: https://viacep.com.br/ — consulta por CEP no cadastro de locais, via HttpClient injetado, DTO e tratamento de erros. Teste `01001-000` e `00000-000`. O endereço retornado é utilizado no cadastro e nos detalhes do evento.

## Catálogo e painéis

O catálogo público apresenta eventos publicados cujo término ainda não ocorreu, com busca textual, filtros por categoria e cidade/UF, ordenação por data ou nome e paginação de seis itens. Os painéis administrativo e do organizador exibem indicadores persistidos de eventos, publicados vigentes, inscrições confirmadas, presenças e certificados. O organizador visualiza somente seus eventos.

## Escopo e limites

Inscrições gratuitas; pagamentos reais/simulados, favoritos, avaliações e notificações não possuem fluxo completo. Encerramento manual após o fim do evento. QR Code disponível para ingresso válido; check-in por código. Certificado imprimível pelo navegador. Não há necessidade de nova migration para os indicadores.

- [Escopo e casos de uso](docs/ESCOPO.md)
- [Modelo de dados](docs/MODELO-DADOS.md)
- [Backend](docs/BACKEND.md)
- [Validação da interface](docs/VALIDACAO-INTERFACE.md)
- [Demonstração e entrega](docs/DEMONSTRACAO.md)

## Autoria

| Integrante | Contribuições identificadas | Commits de referência |
|---|---|---|
| Cauã Coelho ([CauaCoelho](https://github.com/CauaCoelho)) | Estrutura inicial, entidades e associação evento/palestrante | `0712420`, `2661a13`, `50274ab`, `32d207e`, `2c6fb84` |
| Cauã Coelho | Correções de páginas, cadastros, exclusões, edições e README | `9b93544`, `31fdcec`, `93761d8` |
| Kauan Batista ([KauanBS-art](https://github.com/KauanBS-art)) | Entidades, autenticação JWT, autorização, publicação, lotes e entidades complementares | `cda8f5e`, `a34c1ac`, `ca56c5d`, `6ea67c7`, `d1e9486` |
| Kauan Batista | Inscrições, ingressos, QR Code, check-in e certificados | `2528f0e`, `4c00dda`, `9609536`, `3ab423d`, `61126a9` |
| Kauan Batista | ViaCEP, seed, documentação e proteção da chave JWT | `9113b4a`, `98674fe`, `6a16c46`, `fa74c25`, `c0a970a` |
| Kauan Batista | Integração de regras, CRUD seguro, cancelamento, gerenciamento administrativo | `0109e1e`, `26e6bb9`, `eebfe9a` |
| Kauan Batista | Encerramento, certificado imprimível, aceite, indicadores, responsividade e catálogo | `597d37c`, `5792806`, `777b391`, `75bb3a4` |

Referências baseadas no histórico de commits sem merges fornecido pelos integrantes. A contagem do histórico completo naquele momento foi de 35 commits de Kauan e 10 de Cauã (duas identidades de e-mail). A contagem não mede esforço individual. Não se presume coautoria a partir de mensagens de commit; eventuais trabalhos em par devem ser descritos pelos próprios integrantes conforme a participação real.

## Versão e entrega

Última alteração funcional identificada no histórico fornecido: `75bb3a4`. O hash definitivo da entrega, incluindo a revisão documental, deve ser obtido com `git rev-parse HEAD` após o último commit/merge e informado separadamente ao professor. Confirmar acesso de `jhoseju@gmail.com` ao repositório e entregar a apresentação.
