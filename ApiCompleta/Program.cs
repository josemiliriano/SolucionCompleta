using Application.Categoria;
using Application.Producto;
using Domain.Entidades;
using Infractructure.Data;
using Infractructure.Repository;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<MyDataContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddControllers();
builder.Services.AddScoped(typeof(GeneralRepository<Category>));
builder.Services.AddScoped<ICategoryAppService, CategoryAppService>();
builder.Services.AddScoped<GeneralRepository<Category>>();
builder.Services.AddScoped(typeof(GeneralRepository<Product>));
builder.Services.AddScoped<IProductAppService, ProductAppService>();
builder.Services.AddScoped<GeneralRepository<Product>>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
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
