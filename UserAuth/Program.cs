using FluentValidation;
using FluentValidation.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// --- СЕКЦИЯ СЕРВИСОВ ---
builder.Services.AddControllers(); // ОБЯЗАТЕЛЬНО: это включает поддержку UserController
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Валидация
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<UserValidator>();

var app = builder.Build();

// --- СЕКЦИЯ MIDDLEWARE (ПОРЯДОК ВАЖЕН) ---

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Чтобы работал index.html из папки wwwroot
app.UseDefaultFiles(); 
app.UseStaticFiles();

app.UseHttpsRedirection();

// Маппинг контроллеров
app.MapControllers(); 

// Стандартный прогноз (можно оставить или удалить)
app.MapGet("/weatherforecast", () => {
    return new { message = "API works" };
});

app.Run();
