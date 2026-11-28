# BiblioTeca

Sistema de gestión de biblioteca hecho en C# con Windows Forms, SQL Server LocalDB y arquitectura en capas. Proyecto de Programación Orientada a Objetos del equipo JVA.

## Qué hace
- Registra autores, categorías y libros.
- Busca libros por título, autor, categoría o ISBN.
- Valida reglas como el ISBN único (10 o 13 dígitos).

## Estructura de la solución
- BiblioTeca.Entidades: clases del dominio (Autor, Categoria, Libro).
- BiblioTeca.Datos: conexión a SQL Server y repositorios.
- BiblioTeca.Negocio: reglas y validaciones.
- BiblioTeca.Presentacion: ventana de Windows Forms (proyecto de inicio).

## Requisitos
- Visual Studio 2026 (o una versión reciente de Visual Studio 2022) con la carga de trabajo Desarrollo de escritorio de .NET y la de Almacenamiento y procesamiento de datos.
- SQL Server LocalDB, que se instala con Visual Studio.
- .NET 10.

## Cómo instalarlo
1. Clonar el repositorio desde Visual Studio con Clonar un repositorio.
2. Abrir BiblioTeca.slnx.
3. En el Explorador de objetos de SQL Server, conectarse a (localdb)\MSSQLLocalDB.
4. Abrir una consulta nueva y ejecutar el contenido de CrearBaseDatos.sql.
5. Abrir otra consulta nueva y ejecutar el contenido de DatosPrueba.sql.
6. Establecer BiblioTeca.Presentacion como proyecto de inicio y presionar el botón verde para ejecutar.

## Equipo JVA
- Jennifer Lucero Meza Avila
- Victoria Maya Cervantes Ortega
- Ithchel Arlena Hernández Pérez
