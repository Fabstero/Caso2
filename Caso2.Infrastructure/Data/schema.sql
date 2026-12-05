-- =========================================================================
-- Clínica Veterinaria Mascotas Costa Rica - Esquema SQL Server
-- Curso: Programación Avanzada (SC-701) - Caso Práctico #2
-- =========================================================================

IF DB_ID(N'MascotasCostaRicaDB') IS NULL
BEGIN
    CREATE DATABASE [MascotasCostaRicaDB];
END
GO

USE [MascotasCostaRicaDB];
GO

-- 1. Tabla de Dueños
CREATE TABLE [dbo].[Duenos] (
    [IdDueno] INT IDENTITY(1,1) NOT NULL,
    [Nombre] NVARCHAR(150) NOT NULL,
    [Telefono] VARCHAR(8) NOT NULL,
    CONSTRAINT [PK_Duenos] PRIMARY KEY CLUSTERED ([IdDueno] ASC),
    CONSTRAINT [CK_Duenos_Telefono] CHECK (LEN([Telefono]) = 8 AND [Telefono] NOT LIKE '%[^0-9]%')
);
GO

CREATE NONCLUSTERED INDEX [IX_Duenos_Nombre]
    ON [dbo].[Duenos]([Nombre] ASC);
GO

-- 2. Tabla de Mascotas
CREATE TABLE [dbo].[Mascotas] (
    [IdMascota] INT IDENTITY(1,1) NOT NULL,
    [Nombre] NVARCHAR(100) NOT NULL,
    [Especie] NVARCHAR(60) NOT NULL,
    [Edad] INT NOT NULL,
    [IdDueno] INT NOT NULL,
    CONSTRAINT [PK_Mascotas] PRIMARY KEY CLUSTERED ([IdMascota] ASC),
    CONSTRAINT [CK_Mascotas_Edad] CHECK ([Edad] >= 0),
    CONSTRAINT [FK_Mascotas_Duenos_IdDueno] FOREIGN KEY ([IdDueno])
        REFERENCES [dbo].[Duenos] ([IdDueno]) ON DELETE NO ACTION
);
GO

CREATE NONCLUSTERED INDEX [IX_Mascotas_IdDueno]
    ON [dbo].[Mascotas]([IdDueno] ASC);
GO

-- 3. Tabla de Citas Médicas
CREATE TABLE [dbo].[CitasMedicas] (
    [IdCita] INT IDENTITY(1,1) NOT NULL,
    [IdMascota] INT NOT NULL,
    [FechaHora] DATETIME2(0) NOT NULL,
    [Motivo] NVARCHAR(300) NOT NULL,
    CONSTRAINT [PK_CitasMedicas] PRIMARY KEY CLUSTERED ([IdCita] ASC),
    CONSTRAINT [FK_CitasMedicas_Mascotas_IdMascota] FOREIGN KEY ([IdMascota])
        REFERENCES [dbo].[Mascotas] ([IdMascota]) ON DELETE CASCADE
);
GO

-- Impide que una misma mascota tenga dos citas al mismo día y hora
CREATE UNIQUE NONCLUSTERED INDEX [UQ_CitasMedicas_IdMascota_FechaHora]
    ON [dbo].[CitasMedicas]([IdMascota] ASC, [FechaHora] ASC);
GO

CREATE NONCLUSTERED INDEX [IX_CitasMedicas_FechaHora]
    ON [dbo].[CitasMedicas]([FechaHora] ASC);
GO

-- =========================================================================
-- DATOS DE PRUEBA (SEED DATA)
-- =========================================================================

INSERT INTO [dbo].[Duenos] ([Nombre], [Telefono]) VALUES
(N'Carlos Rodríguez Mora', '88112233'),
(N'María Fernanda Solano', '87223344'),
(N'Andrés Jiménez Castro', '86334455'),
(N'Sofía Vargas Brenes', '85445566');
GO

INSERT INTO [dbo].[Mascotas] ([Nombre], [Especie], [Edad], [IdDueno]) VALUES
(N'Max', N'Perro', 4, 1),
(N'Luna', N'Gato', 2, 1),
(N'Rocky', N'Perro', 6, 2),
(N'Kiwi', N'Ave', 1, 3),
(N'Nala', N'Gato', 3, 4);
GO

INSERT INTO [dbo].[CitasMedicas] ([IdMascota], [FechaHora], [Motivo]) VALUES
(1, DATEADD(HOUR, 9, DATEADD(DAY, -15, CAST(CAST(GETDATE() AS DATE) AS DATETIME2(0)))), N'Vacunación anual múltiple y desparasitación'),
(3, DATEADD(MINUTE, 30, DATEADD(HOUR, 14, DATEADD(DAY, -7, CAST(CAST(GETDATE() AS DATE) AS DATETIME2(0))))), N'Control general y limpieza dental'),
(1, DATEADD(HOUR, 10, DATEADD(DAY, 1, CAST(CAST(GETDATE() AS DATE) AS DATETIME2(0)))), N'Revisión de seguimiento post-vacuna'),
(2, DATEADD(MINUTE, 30, DATEADD(HOUR, 11, DATEADD(DAY, 2, CAST(CAST(GETDATE() AS DATE) AS DATETIME2(0))))), N'Control de peso y chequeo preventivo'),
(4, DATEADD(HOUR, 15, DATEADD(DAY, 3, CAST(CAST(GETDATE() AS DATE) AS DATETIME2(0)))), N'Revisión de plumaje y suplementación'),
(5, DATEADD(MINUTE, 30, DATEADD(HOUR, 9, DATEADD(DAY, 5, CAST(CAST(GETDATE() AS DATE) AS DATETIME2(0))))), N'Refuerzo vacuna triple felina');
GO
