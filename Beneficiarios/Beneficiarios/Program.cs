using Beneficiarios.Application.Interfaces;
using Beneficiarios.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddHealthChecks();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IDocumentoIdentidadRepository>(services =>
{
    var configuration = services.GetRequiredService<IConfiguration>();
    var connectionString = configuration.GetConnectionString("Beneficiarios");

    if (string.IsNullOrWhiteSpace(connectionString))
    {
        throw new InvalidOperationException("Falta configurar la conexión Beneficiarios.");
    }

    return new DocumentoIdentidadRepository(connectionString);
});

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.MapHealthChecks("/api/health");

app.Run();
