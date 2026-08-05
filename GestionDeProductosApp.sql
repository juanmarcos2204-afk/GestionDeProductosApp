CREATE TABLE Usuarios (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    NombreUsuario VARCHAR(50) NOT NULL UNIQUE,
    Clave VARCHAR(100) NOT NULL,
    NombreCompleto VARCHAR(100) NOT NULL,
    Rol VARCHAR(30) NOT NULL, -- Ej: 'Administrador', 'Empleado'
    Estado BIT NOT NULL DEFAULT 1 -- 1: Activo, 0: Inactivo
);

-- Insertamos un par de usuarios de prueba
INSERT INTO Usuarios (NombreUsuario, Clave, NombreCompleto, Rol)
VALUES ('admin', '1234', 'Administrador del Sistema', 'Administrador'),
       ('cajero1', '1234', 'Juan Pérez', 'Empleado');