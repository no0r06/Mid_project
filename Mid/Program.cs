using Microsoft.EntityFrameworkCore;
using UMS.DAL.Data;
using Scalar.AspNetCore;
using UMS.DAL.Repositories;
using UMS.BLL.Services;
using UMS.BLL.Mapping;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IRegistrationRepository,
    RegistrationRepository>();

builder.Services.AddScoped<IRegistrationService,
    RegistrationService>();

builder.Services.AddAutoMapper(
    _ => { }, typeof(MappingProfile).Assembly);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
