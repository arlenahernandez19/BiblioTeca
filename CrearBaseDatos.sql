CREATE DATABASE BiblioTeca;
GO

USE BiblioTeca;
GO

CREATE TABLE Autores (
    IdAutor INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Nacionalidad NVARCHAR(50) NULL
);
GO

CREATE TABLE Categorias (
    IdCategoria INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL
);
GO

CREATE TABLE Libros (
    IdLibro INT IDENTITY(1,1) PRIMARY KEY,
    Titulo NVARCHAR(200) NOT NULL,
    ISBN NVARCHAR(20) NOT NULL UNIQUE,
    Ejemplares INT NOT NULL,
    Disponibles INT NOT NULL,
    IdAutor INT NOT NULL,
    IdCategoria INT NOT NULL,
    CONSTRAINT FK_Libros_Autores FOREIGN KEY (IdAutor) REFERENCES Autores(IdAutor),
    CONSTRAINT FK_Libros_Categorias FOREIGN KEY (IdCategoria) REFERENCES Categorias(IdCategoria),
    CONSTRAINT CK_Libros_Ejemplares CHECK (Ejemplares >= 0),
    CONSTRAINT CK_Libros_Disponibles CHECK (Disponibles >= 0 AND Disponibles <= Ejemplares)
);
GO