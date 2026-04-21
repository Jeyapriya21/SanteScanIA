using Microsoft.EntityFrameworkCore;
using SanteScan.Api.Data;
using SanteScan.Api.Services;
using SanteScan.Api.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// 1. SERVICES DE BASE (INDISPENSABLE)
builder.Services.AddControllers(); // Ajoute le support des contrôleurs [ApiController]
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(); // Plus standard que MapOpenApi pour tester l'API

// 2. CONFIGURATION CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        policy => policy.WithOrigins("http://localhost:5173")
                        .AllowAnyMethod()
                        .AllowAnyHeader());
});

// 3. BASE DE DONNÉES
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=santescan.db"));

// 4. INJECTION DE DÉPENDANCES (SERVICES MÉTIER)
builder.Services.AddScoped<IAnalysisService, AnalysisService>();
builder.Services.AddScoped<IOcrService, OcrService>();
builder.Services.AddScoped<IAnalysisWorkflow, AnalysisWorkflow>();
builder.Services.AddHttpClient<IAiService, AiService>();

var app = builder.Build();

// 5. PIPELINE HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(); // Interface visuelle pour tester tes routes
}

app.UseHttpsRedirection();

// IMPORTANT : UseCors doit être AVANT UseAuthorization et APRES UseRouting
app.UseCors("AllowReactApp");

app.UseAuthorization();

// 6. MAPPAGE DES ROUTES (INDISPENSABLE)
app.MapControllers(); // C'est ici que l'API "active" tes Controllers

app.Run();