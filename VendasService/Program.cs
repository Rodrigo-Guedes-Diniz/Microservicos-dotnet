using Microsoft.EntityFrameworkCore;
using VendasService.Dominio.Interfaces;
using VendasService.Infraestrutura.Db;
using VendasService.Infraestrutura.Servicos;

var builder = WebApplication.CreateBuilder(args);

// Pega a connection string do appsettings.json
var connectionString = builder.Configuration.GetConnectionString("ConexaoPadrao");

// Configura o DbContext com SQL Server
builder.Services.AddDbContext<VendaContexto>(options =>
    options.UseSqlServer(connectionString));

// Injeta dependências
builder.Services.AddScoped<IVendaRepositorio, VendaRepositorio>();

// Adiciona controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configuração do pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
