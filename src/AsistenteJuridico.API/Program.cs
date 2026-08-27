using System.Text;
using AsistenteJuridico.API.Services;
using AsistenteJuridico.Core.Interfaces;
using AsistenteJuridico.Infrastructure.Data;
using AsistenteJuridico.Infrastructure.Entities;
using AsistenteJuridico.Services.Analysis;
using AsistenteJuridico.Services.Connectors;
using AsistenteJuridico.Services.Context;
using AsistenteJuridico.Services.LLM;
using AsistenteJuridico.Services.Orchestration;
using AsistenteJuridico.Services.Response;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequiredLength = 8;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = true;
    options.Password.RequireDigit = true;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

// JWT Authentication
var jwtSecret = builder.Configuration["JWT:Secret"]
    ?? throw new InvalidOperationException("JWT:Secret no está configurado.");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
        ValidateIssuer = false,
        ValidateAudience = false,
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddScoped<JwtTokenService>();

// HttpClient for scrapers
builder.Services.AddHttpClient<ScijConnector>(client =>
{
    client.DefaultRequestHeaders.Add("User-Agent",
        "AsistenteJuridicoBot/1.0 (legal research; contact: legal@asistentejuridico.cr)");
    client.Timeout = TimeSpan.FromSeconds(15);
});
builder.Services.AddHttpClient<DocumentCollector>(client =>
{
    client.DefaultRequestHeaders.Add("User-Agent",
        "AsistenteJuridicoBot/1.0 (legal research; contact: legal@asistentejuridico.cr)");
    client.Timeout = TimeSpan.FromSeconds(20);
});

// Legal pipeline services
builder.Services.AddScoped<IQueryAnalyzer, QueryAnalyzer>();
builder.Services.AddScoped<ISearchPlanner, SearchPlanner>();
builder.Services.AddScoped<ILegalSourceConnector, ScijConnector>();
builder.Services.AddScoped<IDocumentCollector, DocumentCollector>();
builder.Services.AddScoped<IContextBuilder, ContextBuilder>();
builder.Services.AddScoped<ILLMProvider, ClaudeProvider>();
builder.Services.AddScoped<ICitationBuilder, CitationBuilder>();
builder.Services.AddScoped<IResponseBuilder, ResponseBuilder>();
builder.Services.AddScoped<ConsultaOrchestrator>();

// Controllers + OpenAPI
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// CORS — permitir Angular en desarrollo
builder.Services.AddCors(options =>
{
    options.AddPolicy("DevelopmentPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:4200", "http://localhost:4201")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Crear roles si no existen (Admin, User)
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    foreach (var role in new[] { "Admin", "User" })
    {
        if (!await roleManager.RoleExistsAsync(role))
            await roleManager.CreateAsync(new IdentityRole(role));
    }
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("DevelopmentPolicy");
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
