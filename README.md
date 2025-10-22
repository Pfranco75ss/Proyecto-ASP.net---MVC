1. Resumen del proyecto - Tecnica

Es una aplicacion Web con el objetivo de hacer un CRUD de Libros

2. Tecnologías utilizadas

- Lenguaje: C#
- Frameworks: ASP.NET Framework (From MVC)
- Diseño web: Creacion de las vistas a partir de las acciones CRUD, predefinidas de bootstrap
- Base de datos: SQL Server 

3. Arquitectura del proyecto

- Patrón MVC: Implementado para la aplicación web de ASP.NET, separando la lógica de la interfaz de usuario.
  * Modelo: Para el modelo se utilizo ADO.NET Data Model para la Base de datos y obtendremos las tablas que hayamos asignado en la DB
  * Controlador: Agregamos un controlador de MVC 5 con acciones de lectura y escritura para que nos traiga los metodos del CRUD (dentro de los cuales programamos las funciones)
  * Vista: y para la vista en cada accion del CRUD al darle agregar vista podemos seleccionar un Vista de MVC 5

