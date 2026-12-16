USE BiblioTeca;
GO

IF OBJECT_ID('Prestamos', 'U') IS NULL
BEGIN
    CREATE TABLE Prestamos (
        IdPrestamo INT IDENTITY(1,1) PRIMARY KEY,
        IdLector INT NOT NULL,
        IdLibro INT NOT NULL,
        FechaPrestamo DATE NOT NULL,
        FechaLimite DATE NOT NULL,
        FechaDevolucion DATE NULL,
        Multa DECIMAL(10,2) NOT NULL DEFAULT 0,
        CONSTRAINT FK_Prestamos_Lectores FOREIGN KEY (IdLector) REFERENCES Lectores(IdLector),
        CONSTRAINT FK_Prestamos_Libros FOREIGN KEY (IdLibro) REFERENCES Libros(IdLibro),
        CONSTRAINT CK_Prestamos_Multa CHECK (Multa >= 0)
    );
END
GO