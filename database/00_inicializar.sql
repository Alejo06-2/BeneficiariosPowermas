USE master;
GO

IF DB_ID(N'BeneficiariosPowermas') IS NULL
    CREATE DATABASE BeneficiariosPowermas;
GO

USE BeneficiariosPowermas;
GO

:r database/01_esquema.sql
GO

:r database/02_documentos_ejemplo.sql
GO

:r database/03_procedimientos.sql
GO

EXEC dbo.DocumentoIdentidad_ListarActivos;
GO
