using backend.Services;
using backend.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Добавляем контроллеры
builder.Services.AddControllers();

// Добавляем Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Регистрируем наш сервис (заготовка для ЛР8)
builder.Services.AddScoped<IRequestService, RequestService>();

builder.Services.AddDbContext<AppDbContext>(options =>
    options
        .UseNpgsql(builder.Configuration.GetConnectionString("Default"))
        .UseSnakeCaseNamingConvention());

var app = builder.Build();

// Включаем Swagger только в режиме разработки
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Служебные эндпоинты под твой проект
app.MapGet("/health", () => Results.Ok("ok"));

app.MapGet("/info", () => Results.Ok(new
{
    Application = "АИС БиблиоКонтроль",
    Environment = app.Environment.EnvironmentName,
    Version = "1.0.0-LR7"
}));

app.Run();