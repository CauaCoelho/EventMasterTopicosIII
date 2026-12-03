using System.Security.Claims;
using System.Text;
using EventMaster.Data.Context;
using EventMaster.Data.Seed;
using EventMaster.Domain.Entities;
using EventMaster.Web.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// Banco de dados
builder.Services.AddDbContext<EventMasterDbContext>(
    options => options.UseSqlServer(
        builder.Configuration.GetConnectionString(
            "DefaultConnection"
        )
    )
);

// Serviços
builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<TokenService>();
builder.Services.AddScoped<UsuarioAtualService>();
builder.Services.AddScoped<InscricaoService>();
builder.Services.AddScoped<CertificadoService>();

// Integração com a API externa ViaCEP
builder.Services.AddHttpClient<CepService>(client =>
{
    client.BaseAddress =
        new Uri("https://viacep.com.br/");

    client.Timeout =
        TimeSpan.FromSeconds(10);

    client.DefaultRequestHeaders.Accept.ParseAdd(
        "application/json");
});

builder.Services.AddScoped<
    IPasswordHasher<Usuario>,
    PasswordHasher<Usuario>
>();

// Configuração JWT
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException(
        "A chave JWT não foi configurada."
    );

var jwtIssuer = builder.Configuration["Jwt:Issuer"]
    ?? throw new InvalidOperationException(
        "O emissor JWT não foi configurado."
    );

var jwtAudience = builder.Configuration["Jwt:Audience"]
    ?? throw new InvalidOperationException(
        "A audiência JWT não foi configurada."
    );

if (Encoding.UTF8.GetByteCount(jwtKey) < 32)
{
    throw new InvalidOperationException(
        "A chave JWT precisa ter pelo menos 32 bytes."
    );
}

// Autenticação
builder.Services
    .AddAuthentication(
        JwtBearerDefaults.AuthenticationScheme
    )
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = jwtIssuer,

                ValidateAudience = true,
                ValidAudience = jwtAudience,

                ValidateLifetime = true,

                ValidateIssuerSigningKey = true,
                IssuerSigningKey =
                    new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtKey)
                    ),

                ClockSkew = TimeSpan.Zero
            };

        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                var identificador = context.Principal?
                    .FindFirst(ClaimTypes.NameIdentifier)?
                    .Value;

                if (!int.TryParse(
                    identificador,
                    out int usuarioId))
                {
                    context.Fail("Usuário inválido.");
                    return;
                }

                var db = context.HttpContext
                    .RequestServices
                    .GetRequiredService<EventMasterDbContext>();

                var usuario = await db.Usuarios
                    .AsNoTracking()
                    .FirstOrDefaultAsync(
                        u => u.Id == usuarioId && u.Ativo
                    );

                if (usuario == null)
                {
                    context.Fail("Usuário inativo ou inexistente.");
                    return;
                }

                var perfilToken = context.Principal?
                    .FindFirst(ClaimTypes.Role)?.Value;

                if (perfilToken != usuario.Perfil.ToString())
                {
                    context.Fail(
                        "Perfil alterado. Realize o login novamente."
                    );
                }
            }
        };
    });

// Autorização
builder.Services.AddAuthorization();

// Swagger
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "EventMaster API",
        Version = "v1",
        Description =
            "API para gerenciamento de eventos e ingressos."
    });

    options.AddSecurityDefinition(
        "Bearer",
        new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description =
                "Informe o token JWT obtido no login."
        }
    );

    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecuritySchemeReference(
                    "Bearer",
                    document
                ),
                new List<string>()
            }
        }
    );
});

var app = builder.Build();

// Ambiente de desenvolvimento
if (app.Environment.IsDevelopment())
{
    await using var scope =
        app.Services.CreateAsyncScope();

    var context = scope.ServiceProvider
        .GetRequiredService<EventMasterDbContext>();

    var passwordHasher = scope.ServiceProvider
        .GetRequiredService<IPasswordHasher<Usuario>>();

    // Aplica migrations pendentes
    await context.Database.MigrateAsync();

    var senhaAdministrador =
        app.Configuration["Seed:SenhaAdministrador"];

    var senhaOrganizador =
        app.Configuration["Seed:SenhaOrganizador"];

    var senhaParticipante =
        app.Configuration["Seed:SenhaParticipante"];

    if (!string.IsNullOrWhiteSpace(senhaAdministrador) &&
        !string.IsNullOrWhiteSpace(senhaOrganizador))
    {
        await UsuarioSeed.InicializarAsync(
            context,
            (usuario, senha) =>
                passwordHasher.HashPassword(usuario, senha),
            senhaAdministrador,
            senhaOrganizador
        );

        app.Logger.LogInformation(
            "Seed de administrador e organizador concluído.");

        if (!string.IsNullOrWhiteSpace(senhaParticipante))
        {
            await DemonstracaoSeed.InicializarAsync(
                context,
                (usuario, senha) =>
                    passwordHasher.HashPassword(usuario, senha),
                senhaParticipante
            );

            app.Logger.LogInformation(
                "Seed de demonstração do EventMaster concluído.");
        }
        else
        {
            app.Logger.LogWarning(
                "Seed de demonstração não executado. " +
                "Configure Seed:SenhaParticipante.");
        }
    }
    else
    {
        app.Logger.LogWarning(
            "Seed de usuários não executado. " +
            "Configure as senhas de demonstração.");
    }

    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();