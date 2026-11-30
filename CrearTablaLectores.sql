USE BiblioTeca;
GO

IF OBJECT_ID('Lectores', 'U') IS NULL
BEGIN
    CREATE TABLE Lectores (
        IdLector INT IDENTITY(1,1) PRIMARY KEY,
        Nombre NVARCHAR(100) NOT NULL,
        Telefono NVARCHAR(20) NULL,
        Correo NVARCHAR(100) NULL,
        NumeroCredencial NVARCHAR(20) NOT NULL UNIQUE,
        MultaPendiente DECIMAL(10,2) NOT NULL DEFAULT 0,
        CONSTRAINT CK_Lectores_Multa CHECK (MultaPendiente >= 0)
    );
END
GO

INSERT INTO Lectores (Nombre, Telefono, Correo, NumeroCredencial)
SELECT v.Nombre, v.Telefono, v.Correo, v.Credencial
FROM (VALUES
    (N'Ana López', N'6671000001', N'ana.lopez@correo.com', N'L-0001'),
    (N'Carlos Ramírez', N'6671000002', N'carlos.ramirez@correo.com', N'L-0002'),
    (N'María Fernández', N'6671000003', N'maria.fernandez@correo.com', N'L-0003'),
    (N'Luis Hernández', N'6671000004', N'luis.hernandez@correo.com', N'L-0004'),
    (N'Sofía Torres', N'6671000005', N'sofia.torres@correo.com', N'L-0005')
) AS v(Nombre, Telefono, Correo, Credencial)
WHERE NOT EXISTS (SELECT 1 FROM Lectores l WHERE l.NumeroCredencial = v.Credencial);
GO