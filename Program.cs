using DB_WebAPI_lib;
using DB_WebAPI_lib.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
//Connection string preparation
builder.Services.AddDbContext<DB_WebAPI_lib.Repository.CustomerDBDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("AbhiConnection")));

// Adding policies for CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder =>
        {
            builder.WithOrigins("http://localhost:3000")
                   .AllowAnyMethod()
                   .AllowAnyHeader();
        });
});


//MEdiator adding
builder.Services.AddScoped<Mediator>();
// 2. Register DbContext with SQL Server provider (scoped by default)
//builder.Services.AddDbContext<CustomerDBDbContext>(options =>
//    options.UseSqlServer(connectionString));
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();
app.UseCors("AllowAll");

app.MapControllers();

app.Run();
