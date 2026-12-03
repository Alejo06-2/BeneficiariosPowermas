SET NOCOUNT ON;
SET XACT_ABORT ON;

IF DB_NAME() <> N'BeneficiariosPowermas'
    THROW 50001, 'Ejecuta esta carga en la base local BeneficiariosPowermas.', 1;

DECLARE @TipoDocumentoId int;

SELECT @TipoDocumentoId = Id
FROM dbo.DocumentoIdentidad
WHERE Abreviatura = 'PAS' AND Pais = N'Perú' AND Activo = 1 AND Longitud = 9 AND SoloNumeros = 0;

IF @TipoDocumentoId IS NULL
    THROW 50002, 'Primero carga el catálogo de documentos del proyecto.', 1;

DECLARE @Insertados int;

BEGIN TRANSACTION;

WITH Digitos (Valor) AS
(
    SELECT Valor FROM (VALUES (0), (1), (2), (3), (4), (5), (6), (7), (8), (9)) AS v (Valor)
), Pruebas AS
(
    SELECT CONCAT('DEMO', RIGHT('00000' + CONVERT(varchar(5), a.Valor * 100 + b.Valor * 10 + c.Valor + 1), 5)) AS Numero
    FROM Digitos AS a
    CROSS JOIN Digitos AS b
    CROSS JOIN Digitos AS c
)
INSERT INTO dbo.Beneficiario (Nombres, Apellidos, DocumentoIdentidadId, NumeroDocumento, FechaNacimiento, Sexo)
SELECT 'Beneficiario', 'Prueba ' + RIGHT(prueba.Numero, 5), @TipoDocumentoId, prueba.Numero, '20000515', 'F'
FROM Pruebas AS prueba
WHERE NOT EXISTS
(
    SELECT 1
    FROM dbo.Beneficiario AS existente WITH (UPDLOCK, HOLDLOCK)
    WHERE existente.DocumentoIdentidadId = @TipoDocumentoId
      AND existente.NumeroDocumento = prueba.Numero
);

SET @Insertados = @@ROWCOUNT;

COMMIT TRANSACTION;

SELECT @Insertados AS RegistrosInsertados, COUNT(*) AS TotalBeneficiarios
FROM dbo.Beneficiario;
