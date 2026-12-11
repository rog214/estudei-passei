using System.Text;
using System.Threading.RateLimiting;
using EstudeiPassei.Api.Data;
using EstudeiPassei.Api.Repositories;
using EstudeiPassei.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

if (File.Exists(".env"))
{
    DotNetEnv.Env.Load();
}

builder.Configuration.AddEnvironmentVariables();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    });

builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IDashboardRepository, DashboardRepository>();
builder.Services.AddScoped<IEspacosTrabalhoRepository, EspacosTrabalhoRepository>();
builder.Services.AddScoped<IPaginasRepository, PaginasRepository>();

builder.Services.AddScoped<TokenService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IEspacosTrabalhoService, EspacosTrabalhoService>();
builder.Services.AddScoped<IPaginasService, PaginasService>();

var origensPermitidas = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>()
    ?? new[] { "http://localhost:4200" };

builder.Services.AddCors(options =>
{
    options.AddPolicy("PoliticaCliente", policy =>
    {
        policy.WithOrigins(origensPermitidas)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.OnRejected = async (context, token) =>
    {
        context.HttpContext.Response.ContentType = "application/json";
        await context.HttpContext.Response.WriteAsJsonAsync(
            new { mensagem = "Muitas tentativas. Aguarde um momento e tente novamente." },
            cancellationToken: token);
    };

    options.AddPolicy("auth", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "desconhecido",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 20,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            }));
});

var stringConexao = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=App_Data/EstudeiPassei.db";

GarantirDiretorioBanco(stringConexao);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(stringConexao)
           .ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning)));

var configuracaoJwt = builder.Configuration.GetSection("JwtSettings");
var chaveSecreta = configuracaoJwt["Secret"]
    ?? throw new InvalidOperationException("Chave secreta JWT não encontrada.");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ClockSkew = TimeSpan.FromSeconds(30),
            ValidIssuer = configuracaoJwt["Issuer"],
            ValidAudience = configuracaoJwt["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(chaveSecreta))
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
else
{
    app.UseExceptionHandler(errorApp =>
    {
        errorApp.Run(async context =>
        {
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(new { mensagem = "Erro interno no servidor." });
        });
    });
    app.UseHsts();
}

using (var escopo = app.Services.CreateScope())
{
    var db = escopo.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();
    db.Database.ExecuteSqlRaw(@"
        CREATE TABLE IF NOT EXISTS RefreshTokens (
            Id TEXT NOT NULL CONSTRAINT PK_RefreshTokens PRIMARY KEY,
            TokenHash TEXT NOT NULL,
            UsuarioId TEXT NOT NULL,
            CriadoEm TEXT NOT NULL,
            ExpiraEm TEXT NOT NULL,
            RevogadoEm TEXT NULL,
            CONSTRAINT FK_RefreshTokens_Usuarios_UsuarioId FOREIGN KEY (UsuarioId) REFERENCES Usuarios (Id) ON DELETE CASCADE
        );
        CREATE UNIQUE INDEX IF NOT EXISTS IX_RefreshTokens_TokenHash ON RefreshTokens (TokenHash);
        CREATE INDEX IF NOT EXISTS IX_RefreshTokens_UsuarioId ON RefreshTokens (UsuarioId);
    ");
}

app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
});

app.UseHttpsRedirection();
app.UseDefaultFiles();
app.UseStaticFiles();

app.Use(async (context, next) =>
{
    context.Response.Headers.Append("X-Content-Type-Options", "nosniff");
    await next();
});

app.UseCors("PoliticaCliente");
app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapFallbackToFile("index.html");

app.Run();

static void GarantirDiretorioBanco(string stringConexao)
{
    var partes = stringConexao.Split('=', ';');
    var caminhoBanco = "App_Data/EstudeiPassei.db";

    for (var i = 0; i < partes.Length - 1; i++)
    {
        if (partes[i].Trim().Equals("Data Source", StringComparison.OrdinalIgnoreCase))
        {
            caminhoBanco = partes[i + 1].Trim();
        }
    }

    var diretorio = Path.GetDirectoryName(caminhoBanco);
    if (!string.IsNullOrEmpty(diretorio) && !Directory.Exists(diretorio))
    {
        Directory.CreateDirectory(diretorio);
    }
}
