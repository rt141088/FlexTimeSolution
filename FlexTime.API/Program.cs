using FlexTime.Application.Interfaces;
using FlexTime.Application.Services;
using FlexTime.Domain.Repositories;
using FlexTime.Infrastructure.Data;
using FlexTime.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DB
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// DI
builder.Services.AddScoped<IWorkRecordRepository, WorkRecordRepository>();
builder.Services.AddScoped<IWorkRecordService, WorkRecordServiceImpl>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();
