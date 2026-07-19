-- =========================================================
-- Base de datos: BuildTrackDB
-- Sistema Automatizado de Control de Asistencia mediante QR
-- Empresa: BuildTrack Solution
-- Instancia sugerida: THEVICTOROG\SQLEXPRESS (Autenticacion Windows)
-- =========================================================

USE master;
GO

IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'BuildTrackDB')
BEGIN
    CREATE DATABASE BuildTrackDB;
END
GO

USE BuildTrackDB;
GO

-- Se eliminan primero las tablas que dependen de otras (Asistencias depende de Empleados)
IF OBJECT_ID('dbo.Asistencias', 'U') IS NOT NULL DROP TABLE dbo.Asistencias;
GO
IF OBJECT_ID('dbo.Empleados', 'U') IS NOT NULL DROP TABLE dbo.Empleados;
GO
IF OBJECT_ID('dbo.Usuarios', 'U') IS NOT NULL DROP TABLE dbo.Usuarios;
GO

-- ================= Tabla: Empleados =================
CREATE TABLE dbo.Empleados (
    IdEmpleado   INT IDENTITY(1,1) PRIMARY KEY,
    Cedula       VARCHAR(10)  NOT NULL UNIQUE,
    Nombres      VARCHAR(100) NOT NULL,
    Apellidos    VARCHAR(100) NOT NULL,
    Cargo        VARCHAR(50)  NOT NULL,
    CodigoQR     VARCHAR(50)  NOT NULL UNIQUE, -- valor unico codificado en el QR
    Estado       BIT NOT NULL DEFAULT 1,       -- 1 = activo, 0 = inactivo
    FechaRegistro DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- ================= Tabla: Usuarios (login del sistema) =================
CREATE TABLE dbo.Usuarios (
    IdUsuario      INT IDENTITY(1,1) PRIMARY KEY,
    NombreUsuario  VARCHAR(50)  NOT NULL UNIQUE,
    Contrasena     VARCHAR(100) NOT NULL,
    Rol            VARCHAR(20)  NOT NULL, -- Administrador / RRHH
    Estado         BIT NOT NULL DEFAULT 1
);
GO

-- ================= Tabla: Asistencias =================
CREATE TABLE dbo.Asistencias (
    IdAsistencia INT IDENTITY(1,1) PRIMARY KEY,
    IdEmpleado   INT NOT NULL FOREIGN KEY REFERENCES dbo.Empleados(IdEmpleado),
    Fecha        DATE NOT NULL DEFAULT CAST(GETDATE() AS DATE),
    HoraEntrada  TIME NULL,
    HoraSalida   TIME NULL,
    Observacion  VARCHAR(150) NULL
);
GO

-- ================= Usuario administrador por defecto =================
INSERT INTO dbo.Usuarios (NombreUsuario, Contrasena, Rol)
VALUES ('admin', 'admin123', 'Administrador');
GO

-- ================= Datos de prueba (opcional) =================
INSERT INTO dbo.Empleados (Cedula, Nombres, Apellidos, Cargo, CodigoQR)
VALUES
('1800000001', 'Ariana', 'Rodriguez', 'Analista de Sistemas', 'BT-EMP-0001'),
('1800000002', 'Edison', 'Andagana', 'Desarrollador', 'BT-EMP-0002'),
('1800000003', 'Jordi',  'Villacis',  'Soporte Tecnico', 'BT-EMP-0003');
GO
