namespace Beneficiarios.Application.Exceptions;

public sealed class DocumentoDuplicadoException(Exception innerException)
    : Exception("Ya existe un beneficiario con ese tipo y número de documento.", innerException);
