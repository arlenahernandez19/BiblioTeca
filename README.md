# BiblioTeca

Sistema de gestión de biblioteca hecho en C# con Windows Forms, SQL Server LocalDB y arquitectura en capas. Proyecto de Programación Orientada a Objetos del equipo JVA.

## Qué hace
- Registra, busca y elimina libros, autores y categorías.
- Busca libros por título, autor, categoría o ISBN.
- Administra lectores: agregar, buscar, modificar y eliminar.
- Registra préstamos y devoluciones, con multa por días de retraso (en desarrollo).
- Valida reglas como el ISBN único (10 o 13 dígitos), la credencial única de cada lector y el máximo de 3 libros prestados por lector.

## Estructura de la solución
- BiblioTeca.Entidades: clases del dominio (Autor, Categoria, Libro, Persona, Lector, Bibliotecario, Prestamo).
- BiblioTeca.Datos: conexión a SQL Server y repositorios.
- BiblioTeca.Negocio: reglas y validaciones.
- BiblioTeca.Presentacion: ventanas de Windows Forms (proyecto de inicio).

## Requisitos
- Visual Studio 2026 (o una versión reciente de Visual Studio 2022) con la carga de trabajo Desarrollo de escritorio de .NET y la de Almacenamiento y procesamiento de datos.
- SQL Server LocalDB, que se instala con Visual Studio.
- .NET 10.

## Cómo instalarlo
1. Clonar el repositorio desde Visual Studio con Clonar un repositorio.
2. Abrir BiblioTeca.slnx.
3. En el Explorador de objetos de SQL Server, conectarse a (localdb)\MSSQLLocalDB.
4. Abrir una consulta nueva y ejecutar el contenido de CrearBaseDatos.sql.
5. Abrir otra consulta nueva y ejecutar el contenido de CrearTablaLectores.sql.
6. Abrir otra consulta nueva y ejecutar el contenido de CrearTablaPrestamos.sql.
7. Abrir otra consulta nueva y ejecutar el contenido de DatosPrueba.sql.
8. Establecer BiblioTeca.Presentacion como proyecto de inicio y presionar el botón verde para ejecutar.

## Equipo JVA
- Jennifer Lucero Meza Avila
- Victoria Maya Cervantes Ortega
- Ithchel Arlena Hernández Pérez
