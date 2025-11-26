using FarmaciaAPI.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// --------------------------
// Configurar DbContext con SQL Server
// --------------------------
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer("Data Source=DESKTOP-QN6UU53\\SQLPROGRAWEB;Database=FarmaciaBD2;Integrated Security=True;TrustServerCertificate=True;"));

// --------------------------
// Agregar servicios al contenedor
// --------------------------
builder.Services.AddControllers();

// Configurar Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// --------------------------
// Configurar pipeline HTTP
// --------------------------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
