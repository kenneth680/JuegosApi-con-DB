using System;
using JuegosApi.AppServices;
using JuegosApi.Data;
using JuegosApi.DomainServices;
using Microsoft.EntityFrameworkCore;

// Kenneth Ramirez_20241900233

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<JuegoDomainService>();
builder.Services.AddScoped<JuegoAppService>();
builder.Services.AddScoped<CategoriaAppService>();

builder.Services.AddControllers();

var app = builder.Build();

app.MapControllers();
app.Run();