SET XACT_ABORT ON;

BEGIN TRANSACTION;

INSERT INTO dbo.DocumentoIdentidad (Nombre, Abreviatura, Pais, Longitud, SoloNumeros, Activo)
SELECT ejemplo.Nombre, ejemplo.Abreviatura, ejemplo.Pais, ejemplo.Longitud, ejemplo.SoloNumeros, ejemplo.Activo
FROM (VALUES
    (N'Documento Nacional de Identidad', 'DNI', N'Perú', 8, 1, 1),
    (N'Pasaporte', 'PAS', N'Perú', 9, 0, 1),
    (N'Rol Único Tributario', 'RUT', N'Chile', 9, 0, 1),
    (N'Cédula de Ciudadanía', 'CC', N'Colombia', 10, 1, 1)
) AS ejemplo (Nombre, Abreviatura, Pais, Longitud, SoloNumeros, Activo)
WHERE NOT EXISTS
(
    SELECT 1
    FROM dbo.DocumentoIdentidad AS documento WITH (UPDLOCK, HOLDLOCK)
    WHERE documento.Pais = ejemplo.Pais
      AND documento.Abreviatura = ejemplo.Abreviatura
);

COMMIT TRANSACTION;
