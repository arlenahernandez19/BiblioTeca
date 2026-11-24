USE BiblioTeca;
GO

-- Autores (solo se agregan si no existen)
INSERT INTO Autores (Nombre, Nacionalidad)
SELECT v.Nombre, v.Nacionalidad
FROM (VALUES
    (N'Gabriel García Márquez', N'Colombiana'),
    (N'Julio Cortázar', N'Argentina'),
    (N'Juan Rulfo', N'Mexicana'),
    (N'J. K. Rowling', N'Británica'),
    (N'J. R. R. Tolkien', N'Británica'),
    (N'Frank Herbert', N'Estadounidense')
) AS v(Nombre, Nacionalidad)
WHERE NOT EXISTS (
    SELECT 1 FROM Autores a
    WHERE a.Nombre COLLATE Latin1_General_CI_AI = v.Nombre COLLATE Latin1_General_CI_AI);

-- Categorías (solo se agregan si no existen)
INSERT INTO Categorias (Nombre)
SELECT v.Nombre
FROM (VALUES
    (N'Novela'), (N'Cuentos'), (N'Fantasía'), (N'Ciencia ficción')
) AS v(Nombre)
WHERE NOT EXISTS (
    SELECT 1 FROM Categorias c
    WHERE c.Nombre COLLATE Latin1_General_CI_AI = v.Nombre COLLATE Latin1_General_CI_AI);

-- Libros (solo se agregan si el ISBN no existe)
INSERT INTO Libros (Titulo, ISBN, Ejemplares, Disponibles, IdAutor, IdCategoria)
SELECT v.Titulo, v.ISBN, v.Ejemplares, v.Ejemplares, a.IdAutor, c.IdCategoria
FROM (VALUES
    (N'El amor en los tiempos del cólera', N'9781000000011', 2, N'Gabriel García Márquez', N'Novela'),
    (N'Crónica de una muerte anunciada', N'9781000000028', 3, N'Gabriel García Márquez', N'Novela'),
    (N'Rayuela', N'9781000000035', 2, N'Julio Cortázar', N'Novela'),
    (N'Bestiario', N'9781000000042', 1, N'Julio Cortázar', N'Cuentos'),
    (N'Pedro Páramo', N'9781000000059', 4, N'Juan Rulfo', N'Novela'),
    (N'El llano en llamas', N'9781000000066', 2, N'Juan Rulfo', N'Cuentos'),
    (N'Harry Potter y la piedra filosofal', N'9781000000073', 5, N'J. K. Rowling', N'Fantasía'),
    (N'El Hobbit', N'9781000000080', 3, N'J. R. R. Tolkien', N'Fantasía'),
    (N'Dune', N'9781000000097', 2, N'Frank Herbert', N'Ciencia ficción')
) AS v(Titulo, ISBN, Ejemplares, Autor, Categoria)
JOIN Autores a ON a.Nombre COLLATE Latin1_General_CI_AI = v.Autor COLLATE Latin1_General_CI_AI
JOIN Categorias c ON c.Nombre COLLATE Latin1_General_CI_AI = v.Categoria COLLATE Latin1_General_CI_AI
WHERE NOT EXISTS (SELECT 1 FROM Libros l WHERE l.ISBN = v.ISBN);
GO