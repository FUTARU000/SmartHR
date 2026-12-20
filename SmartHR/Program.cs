
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SmartHR.Data;
using SmartHR.Models;
using SmartHR.Services;
using SmartHR.Services.Ai;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// Database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// JWT configuration
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("JWT signing key is missing.");

var jwtIssuer = builder.Configuration["Jwt:Issuer"];
var jwtAudience = builder.Configuration["Jwt:Audience"];

if (Encoding.UTF8.GetByteCount(jwtKey) < 32)
    throw new InvalidOperationException(
        "JWT signing key must be at least 32 bytes.");

builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();

// Uploaded files (CV, lettres de motivation, justificatifs)
builder.Services.AddSingleton<IFileStorageService, FileStorageService>();

// AI (CV analysis). Settings: "Ai" section of appsettings.json.
// API key: dotnet user-secrets set "Ai:ApiKey" "your-key"
builder.Services.Configure<AiOptions>(builder.Configuration.GetSection(AiOptions.SectionName));
builder.Services.AddHttpClient<ICvAnalysisService, GeminiCvAnalysisService>();
builder.Services.AddHttpClient<IPredictionService, GeminiPredictionService>();

// HR indicators (Business Intelligence page and dashboard)
builder.Services.AddScoped<IHrStatsService, HrStatsService>();
builder.Services.AddScoped<IEmployeProfilService, EmployeProfilService>();

// Authentication: Cookies for MVC, JWT for API
builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme =
            CookieAuthenticationDefaults.AuthenticationScheme;

        options.DefaultSignInScheme =
            CookieAuthenticationDefaults.AuthenticationScheme;

        options.DefaultChallengeScheme =
            CookieAuthenticationDefaults.AuthenticationScheme;
    })
    .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";

        options.Cookie.Name = "SmartHR.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;

        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    })
    .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtIssuer,

            ValidateAudience = true,
            ValidAudience = jwtAudience,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey =
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),

            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    });

// Authorization
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy =
        new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder(
            CookieAuthenticationDefaults.AuthenticationScheme)
        .RequireAuthenticatedUser()
        .Build();
});

var app = builder.Build();

// Database connection and initial administrator
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<ApplicationDbContext>();

    var canConnect = db.Database.CanConnect();

    Console.WriteLine($"SmartHR database connected: {canConnect}");

    if (!canConnect)
    {
        throw new InvalidOperationException(
            "Cannot connect to the SmartHR database.");
    }

    // Create the first administrator only if the table is empty.
    if (!db.Set<Administrateur>().Any())
    {
        var admin = new Administrateur
        {
            Nom = "Admin",
            Prenom = "SmartHR",
            Email = "admin@smarthr.com",
            DateCreation = DateTime.UtcNow,
            EstActif = true
        };

        var hasher = new PasswordHasher<Administrateur>();

        admin.MotDePasseHash = hasher.HashPassword(
            admin,
            "SmartHR@2026!"
        );

        db.Set<Administrateur>().Add(admin);
        db.SaveChanges();

        Console.WriteLine("Initial administrator created.");
    }

    // Starter prediction types for the AI Predictions module (only if the table is empty).
    if (!db.Set<TypePrediction>().Any())
    {
        db.Set<TypePrediction>().AddRange(
            new TypePrediction
            {
                Nom = "Risque de départ",
                Description = "Probabilité que l'employé quitte l'entreprise dans les 12 prochains mois."
            },
            new TypePrediction
            {
                Nom = "Potentiel de promotion",
                Description = "Capacité de l'employé à évoluer vers un poste à plus grandes responsabilités."
            },
            new TypePrediction
            {
                Nom = "Risque d'absentéisme",
                Description = "Probabilité d'une hausse des absences de l'employé dans les 6 prochains mois."
            });
        db.SaveChanges();

        Console.WriteLine("Starter prediction types created.");
    }
}

// HTTP pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// Default route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.MapControllers();

app.Run();
