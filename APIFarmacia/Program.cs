using APIFarmacia.APIFarmacia;
using APIFarmacia.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ===========================
// Configuración de DbContext
// ===========================
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ===========================
// Configuración JWT
// ===========================
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("Jwt"));
var jwtSettings = builder.Configuration.GetSection("Jwt").Get<JwtSettings>();
var key = Encoding.UTF8.GetBytes(jwtSettings.Key);

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false;
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key),
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidAudience = jwtSettings.Audience,
            ClockSkew = TimeSpan.Zero
        };
    });

// ===========================
// Habilitar CORS
// ===========================
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});

// ===========================
// Servicios MVC / API
// ===========================
builder.Services.AddControllersWithViews(); // MVC + API

var app = builder.Build();

// ===========================
// Migraciones y Seed inicial
// ===========================
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();      // Aplica migraciones pendientes
    SeedData.Initialize(db);    // Inserta datos iniciales si no existen
}

// ===========================
// Middleware
// ===========================

// Habilitar CORS
app.UseCors();

// Archivos estáticos (index.html primero)
app.UseDefaultFiles();
app.UseStaticFiles();

// Redirección HTTPS
app.UseHttpsRedirection();

// Autenticación / Autorización
app.UseAuthentication();
app.UseAuthorization();

// Mapear rutas MVC / API
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Medicamento}/{action=Index}/{id?}");

app.Run();
