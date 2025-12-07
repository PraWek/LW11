using Microsoft.EntityFrameworkCore;
using NorthwindWebApi.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<NorthwindDbContext>(options =>
    options.UseSqlServer(
        "Server=localhost,1433;Database=Northwind;User Id=sa;Password=XXX777XXX32!;TrustServerCertificate=true;"));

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
app.MapControllers();
app.Run();
