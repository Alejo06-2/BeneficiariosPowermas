using System.ComponentModel.DataAnnotations;
using Beneficiarios.Application.Interfaces;
using Beneficiarios.Application.Services;
using Beneficiarios.Contracts;
using Beneficiarios.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Beneficiarios.Controllers;

[ApiController]
[Route("api/beneficiarios")]
public sealed class BeneficiariosController(IBeneficiarioRepository beneficiarios, BeneficiarioService service) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<Beneficiario>), StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType(typeof(HttpValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
    public async Task<ActionResult<IReadOnlyList<Beneficiario>>> Listar(
        [FromQuery, Range(1, 100)] int? limite,
        [FromQuery, Range(1, int.MaxValue)] int? antesDeId,
        CancellationToken cancellationToken)
    {
        return Ok(await beneficiarios.ListarAsync(limite, antesDeId, cancellationToken));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Beneficiario), StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<Beneficiario>> Obtener(int id, CancellationToken cancellationToken)
    {
        var beneficiario = await beneficiarios.ObtenerAsync(id, cancellationToken);
        return beneficiario is null ? NotFound() : Ok(beneficiario);
    }

    [HttpPost]
    [ProducesResponseType(typeof(Beneficiario), StatusCodes.Status201Created, "application/json")]
    [ProducesResponseType(typeof(HttpValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict, "application/problem+json")]
    public async Task<ActionResult<Beneficiario>> Crear(GuardarBeneficiarioRequest request, CancellationToken cancellationToken)
    {
        var creado = await service.CrearAsync(request.AEntidad(0), cancellationToken);
        return CreatedAtAction(nameof(Obtener), new { id = creado.Id }, creado);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(Beneficiario), StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType(typeof(HttpValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict, "application/problem+json")]
    public async Task<ActionResult<Beneficiario>> Actualizar(
        int id, GuardarBeneficiarioRequest request, CancellationToken cancellationToken)
    {
        var actualizado = await service.ActualizarAsync(request.AEntidad(id), cancellationToken);
        return actualizado is null ? NotFound() : Ok(actualizado);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<IActionResult> Eliminar(int id, CancellationToken cancellationToken)
    {
        return await beneficiarios.EliminarAsync(id, cancellationToken) ? NoContent() : NotFound();
    }
}
