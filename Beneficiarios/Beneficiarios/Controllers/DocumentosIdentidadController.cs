using Beneficiarios.Application.Interfaces;
using Beneficiarios.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Beneficiarios.Controllers;

[ApiController]
[Route("api/documentos-identidad")]
public sealed class DocumentosIdentidadController(IDocumentoIdentidadRepository documentos) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<DocumentoIdentidad>>> ListarActivos(CancellationToken cancellationToken)
    {
        return Ok(await documentos.ListarActivosAsync(cancellationToken));
    }
}
