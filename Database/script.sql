-- 1. Crear base de datos
CREATE DATABASE CrudUsuariosDB;
GO
USE CrudUsuariosDB;
GO

-- 2. Crear tabla
CREATE TABLE Usuarios (
    Id       INT IDENTITY(1,1) PRIMARY KEY,
    Nombre   NVARCHAR(100) NOT NULL,
    Correo   NVARCHAR(100) NOT NULL,
    Telefono NVARCHAR(20)  NULL
);
GO

-- 3. Procedimientos almacenados
CREATE PROCEDURE sp_ListarUsuarios AS
BEGIN
    SELECT Id, Nombre, Correo, Telefono FROM Usuarios ORDER BY Id;
END
GO

CREATE PROCEDURE sp_ObtenerUsuario @Id INT AS
BEGIN
    SELECT Id, Nombre, Correo, Telefono FROM Usuarios WHERE Id = @Id;
END
GO

CREATE PROCEDURE sp_CrearUsuario
    @Nombre NVARCHAR(100), @Correo NVARCHAR(100), @Telefono NVARCHAR(20)
AS
BEGIN
    INSERT INTO Usuarios (Nombre, Correo, Telefono) VALUES (@Nombre, @Correo, @Telefono);
END
GO

CREATE PROCEDURE sp_ActualizarUsuario
    @Id INT, @Nombre NVARCHAR(100), @Correo NVARCHAR(100), @Telefono NVARCHAR(20)
AS
BEGIN
    UPDATE Usuarios SET Nombre = @Nombre, Correo = @Correo, Telefono = @Telefono WHERE Id = @Id;
END
GO

CREATE PROCEDURE sp_EliminarUsuario @Id INT AS
BEGIN
    DELETE FROM Usuarios WHERE Id = @Id;
END
GO

-- Datos de prueba (opcional)
EXEC sp_CrearUsuario 'Ana Pérez', 'ana@correo.com', '809-555-1111';
EXEC sp_CrearUsuario 'Luis Gómez', 'luis@correo.com', '829-555-2222';
GO
