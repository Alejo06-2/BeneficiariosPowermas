CREATE OR ALTER PROCEDURE dbo.Beneficiario_Listar
    @Limite int = NULL,
    @AntesDeId int = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP (ISNULL(@Limite, 2147483647))
        Id, Nombres, Apellidos, DocumentoIdentidadId, NumeroDocumento, FechaNacimiento, Sexo
    FROM dbo.Beneficiario
    WHERE Id <= ISNULL(@AntesDeId - 1, 2147483647)
    ORDER BY Id DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.Beneficiario_Obtener
    @Id int
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, Nombres, Apellidos, DocumentoIdentidadId, NumeroDocumento, FechaNacimiento, Sexo
    FROM dbo.Beneficiario
    WHERE Id = @Id;
END;
GO

CREATE OR ALTER PROCEDURE dbo.Beneficiario_Crear
    @Nombres varchar(100),
    @Apellidos varchar(100),
    @DocumentoIdentidadId int,
    @NumeroDocumento varchar(20),
    @FechaNacimiento date,
    @Sexo char(1)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Beneficiario (Nombres, Apellidos, DocumentoIdentidadId, NumeroDocumento, FechaNacimiento, Sexo)
    OUTPUT inserted.Id, inserted.Nombres, inserted.Apellidos, inserted.DocumentoIdentidadId,
           inserted.NumeroDocumento, inserted.FechaNacimiento, inserted.Sexo
    VALUES (@Nombres, @Apellidos, @DocumentoIdentidadId, @NumeroDocumento, @FechaNacimiento, @Sexo);
END;
GO

CREATE OR ALTER PROCEDURE dbo.Beneficiario_Actualizar
    @Id int,
    @Nombres varchar(100),
    @Apellidos varchar(100),
    @DocumentoIdentidadId int,
    @NumeroDocumento varchar(20),
    @FechaNacimiento date,
    @Sexo char(1)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Beneficiario
    SET Nombres = @Nombres,
        Apellidos = @Apellidos,
        DocumentoIdentidadId = @DocumentoIdentidadId,
        NumeroDocumento = @NumeroDocumento,
        FechaNacimiento = @FechaNacimiento,
        Sexo = @Sexo
    OUTPUT inserted.Id, inserted.Nombres, inserted.Apellidos, inserted.DocumentoIdentidadId,
           inserted.NumeroDocumento, inserted.FechaNacimiento, inserted.Sexo
    WHERE Id = @Id;
END;
GO

CREATE OR ALTER PROCEDURE dbo.Beneficiario_Eliminar
    @Id int
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.Beneficiario
    OUTPUT deleted.Id
    WHERE Id = @Id;
END;
GO

CREATE OR ALTER PROCEDURE dbo.DocumentoIdentidad_ListarActivos
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, Nombre, Abreviatura, Pais, Longitud, SoloNumeros, Activo
    FROM dbo.DocumentoIdentidad
    WHERE Activo = 1
    ORDER BY Pais, Nombre, Id;
END;
GO

CREATE OR ALTER PROCEDURE dbo.DocumentoIdentidad_Obtener
    @Id int
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, Nombre, Abreviatura, Pais, Longitud, SoloNumeros, Activo
    FROM dbo.DocumentoIdentidad
    WHERE Id = @Id;
END;
GO
