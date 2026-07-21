using Microsoft.EntityFrameworkCore;
using PQRSUsuario.Developer.Data;
using PQRSUsuario.Developer.Repository;
using PQRSUsuario.Developer.Repository.Interface;
using PQRSUsuario.Developer.Service;

var builder = WebApplication.CreateBuilder(args);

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
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseAuthorization();

app.MapControllers();

app.MapFallbackToFile("index.html");

app.Run();
