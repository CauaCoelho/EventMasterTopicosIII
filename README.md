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

Para aplicar migrations manualmente ao banco configurado em User Secrets (sem o perfil de execução):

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

## Escopo e limites

Inscrições gratuitas; pagamentos reais/simulados, favoritos, avaliações e notificações não possuem fluxo completo. Encerramento manual após o fim do evento. QR Code disponível para ingresso válido; check-in por código. Certificado imprimível pelo navegador. Não há necessidade de nova migration para os indicadores.

- [Escopo e casos de uso](docs/ESCOPO.md)
- [Modelo de dados](docs/MODELO-DADOS.md)
- [Backend](docs/BACKEND.md)
- [Validação da interface](docs/VALIDACAO-INTERFACE.md)
- [Demonstração e entrega](docs/DEMONSTRACAO.md)

## Autoria

Mapeamento de contribuições e referências preservado do README anterior, sujeito à conferência no histórico Git pelos integrantes.

| Integrante | Funcionalidades e módulos | Commits informados |
|---|---|---|
| **Cauã Coelho** (@CauaCoelho) | • **Entidades, front-end, consumo da API, documentação:** Modelagem das entidades, Integração das telas de usuário, organizador e administrador. | Commit 4e77985 Commit 31fdcec Commit ce43328 Commit 9b93544 Commit 873e72e Commit 2c6fb84 Commit 32d207e Commit 50274ab Commit 2661a13 Commit 0712420  |
| **Kauan Batista** (@KauanBS-art) | • **Domínio, Persistência e Seeds (EventMaster.Domain / EventMaster.Data):** Modelagem das entidades, regras de domínio, enumerações, EventMasterDbContext, migrations (AddUsuarios, AddInscricoesIngressosCheckInCertificados, AddPagamentosAvaliacoesFavoritosNotificacoes) e seeds (UsuarioSeed, DemonstracaoSeed). | Commit cda8f5e Commit a34c1ac Commit ca56c5d Commit d853c02 Commit 6ea67c7 Commit d1f0812 Commit 2528f0e Commit 20b5f02 Commit 4c00dda Commit 86d9956 Commit 9609536 Commit 4d5c2a8 Commit 9113b4a Commit 6a2c342 Commit 413da92 Commit 6a16c46 Commit 4e77985 Commit fa74c25 Commit 3ab423d Commit 61126a9  |

Referências de trabalho em par informadas anteriormente: `4e77985` (inscrição/ingresso), `3ab423d` (check-in/certificado), `31fdcec` (integração). Conferir trailers de coautoria e complementar as contribuições recentes antes da entrega. O hash final deve ser informado separadamente após o último commit (`git rev-parse HEAD`).
