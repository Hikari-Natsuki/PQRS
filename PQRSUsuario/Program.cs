using Microsoft.EntityFrameworkCore;
using PQRSUsuario.Developer.Data;
using PQRSUsuario.Developer.Repository;
using PQRSUsuario.Developer.Repository.Interface;
using PQRSUsuario.Developer.Service;

var builder = WebApplication.CreateBuilder(args);

// Connection string for SQL Server
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("PostgresConnection")));

// Add services to the container.
builder.Services.AddScoped<IPQRSRepository, PQRSRepository>();
builder.Services.AddScoped<PQRSService>();

builder.Services.AddScoped<ITipoPQRSRepository, TipoPQRSRepository>();

builder.Services.AddScoped<ICiudadUsRepository, CiudadUsRepository>();

builder.Services.AddScoped<IFuncionarioResponsable, FuncionarioReponsableRepository>();

builder.Services.AddScoped<IDependenciaRepository, DependenciaRepository>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
