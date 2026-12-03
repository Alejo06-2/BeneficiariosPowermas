SET XACT_ABORT ON;

BEGIN TRANSACTION;

IF OBJECT_ID(N'dbo.DocumentoIdentidad', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.DocumentoIdentidad
    (
        Id int IDENTITY(1,1) NOT NULL,
        Nombre varchar(50) NOT NULL,
        Abreviatura varchar(10) NOT NULL,
        Pais varchar(50) NOT NULL,
        Longitud int NOT NULL,
        SoloNumeros bit NOT NULL,
        Activo bit NOT NULL CONSTRAINT DF_DocumentoIdentidad_Activo DEFAULT (1),

        CONSTRAINT PK_DocumentoIdentidad PRIMARY KEY (Id),
        CONSTRAINT UQ_DocumentoIdentidad_Pais_Abreviatura UNIQUE (Pais, Abreviatura),
        CONSTRAINT CK_DocumentoIdentidad_Longitud CHECK (Longitud BETWEEN 1 AND 20)
    );
END;

IF OBJECT_ID(N'dbo.Beneficiario', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Beneficiario
    (
        Id int IDENTITY(1,1) NOT NULL,
        Nombres varchar(100) NOT NULL,
        Apellidos varchar(100) NOT NULL,
        DocumentoIdentidadId int NOT NULL,
        NumeroDocumento varchar(20) NOT NULL,
        FechaNacimiento date NOT NULL,
        Sexo char(1) NOT NULL,

        CONSTRAINT PK_Beneficiario PRIMARY KEY (Id),
        CONSTRAINT FK_Beneficiario_DocumentoIdentidad FOREIGN KEY (DocumentoIdentidadId)
            REFERENCES dbo.DocumentoIdentidad (Id),
        CONSTRAINT UQ_Beneficiario_Tipo_Numero UNIQUE (DocumentoIdentidadId, NumeroDocumento),
        CONSTRAINT CK_Beneficiario_Sexo CHECK (Sexo COLLATE Latin1_General_100_BIN2 IN ('M', 'F'))
    );
END;

COMMIT TRANSACTION;
