using Microsoft.EntityFrameworkCore;
using Sakanapp.Models;
using System.Text.Json.Serialization; // 1. ده السطر المهم عشان الحل

var builder = WebApplication.CreateBuilder(args);

// تفعيل CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder => builder.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader());
});

// 2. تعديل خدمة Controllers لحل مشكلة التكرار (Object Cycle)
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });

// ربط قاعدة البيانات (MonsterASP)
builder.Services.AddDbContext<Db36834Context>(options =>
    options.UseSqlServer("Server=db36834.public.databaseasp.net;Database=db36834;User Id=db36834;Password=Depi_Project2026;TrustServerCertificate=True;MultipleActiveResultSets=True;"));

// إعدادات Swagger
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

// تفعيل CORS
app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

app.Run();