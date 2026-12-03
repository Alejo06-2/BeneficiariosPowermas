using Beneficiarios.Application.Interfaces;
using Beneficiarios.Application.Services;
using Beneficiarios.Errors;
using Beneficiarios.Infrastructure;
using Beneficiarios.Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(options =>
    options.ModelMetadataDetailsProviders.Add(new SystemTextJsonValidationMetadataProvider()));
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<BeneficiarioExceptionHandler>();
builder.Services.AddHealthChecks();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton(services =>
{
    var configuration = services.GetRequiredService<IConfiguration>();
    var connectionString = configuration.GetConnectionString("Beneficiarios");

    if (string.IsNullOrWhiteSpace(connectionString))
    {
        throw new InvalidOperationException("Falta configurar la conexión Beneficiarios.");
    }

    return new SqlConnectionFactory(connectionString);
});
builder.Services.AddScoped<IDocumentoIdentidadRepository, DocumentoIdentidadRepository>();
builder.Services.AddScoped<IBeneficiarioRepository, BeneficiarioRepository>();
builder.Services.AddScoped<BeneficiarioService>();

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
