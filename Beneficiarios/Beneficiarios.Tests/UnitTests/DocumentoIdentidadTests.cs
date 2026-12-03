using Beneficiarios.Domain.Entities;
using Xunit;

namespace Beneficiarios.Tests.UnitTests;

public class DocumentoIdentidadTests
{
    [Theory]
    [InlineData("01234567", true)]
    [InlineData("1234567", false)]
    [InlineData("123456789", false)]
    [InlineData("A1234567", false)]
    [InlineData("１2345678", false)]
    public void Dni_requiere_ocho_digitos_ascii(string numero, bool esperado)
    {
        var dni = new DocumentoIdentidad(1, "Documento Nacional de Identidad", "DNI", "Perú", 8, true, true);

        Assert.Equal(esperado, dni.AceptaNumero(numero));
    }

    [Fact]
    public void Pasaporte_admite_letras_si_respetan_la_longitud()
    {
        var pasaporte = new DocumentoIdentidad(2, "Pasaporte", "PAS", "Perú", 9, false, true);

        Assert.True(pasaporte.AceptaNumero("AB1234567"));
        Assert.False(pasaporte.AceptaNumero("AB123456"));
    }
}
