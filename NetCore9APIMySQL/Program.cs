using Microsoft.Extensions.DependencyInjection;
using MySql.Data.MySqlClient;
using NetCore9APIMySQL.Data;
using NetCore9APIMySQL.Data.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

//Agregar Swagger para .NET 9
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//Agregar cadena de conexión para MySQL
var mySQLConfiguration = new MySQLConfiguration(builder.Configuration.GetConnectionString("MySqlConnection"));
builder.Services.AddSingleton(mySQLConfiguration);

// Agregar en caso de que sea un proyecto grande
//builder.Services.AddSingleton(new MySqlConnection(builder.Configuration.GetConnectionString("MySqlConnection")));

// Agregar instancia del repositorio. 
builder.Services.AddScoped<ICarRepository, CarRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    //app.MapOpenApi();
    app.UseSwagger(); // para llamar Swagger para .NET 9
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
