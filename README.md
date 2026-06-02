# Sistema de Evaluación de Becas

Aplicación web desarrollada en ASP.NET Core MVC para gestionar solicitudes de becas estudiantiles.

## Requisitos

- Visual Studio 2022
- SQL Server LocalDB
- .NET 8

## Instalación

1. Clonar el repositorio desde GitHub.
2. Abrir la solución SistemaBecasWeb en Visual Studio.
3. Restaurar los paquetes NuGet.
4. Ejecutar las migraciones de Entity Framework.
5. Ejecutar la aplicación.

## Uso

1. Registrar una nueva solicitud de beca.
2. Ingresar los datos del estudiante.
3. Guardar la solicitud.
4. El sistema calculará automáticamente el puntaje.
5. Revisar el resultado preliminar obtenido.
6. Gestionar solicitudes mediante edición, consulta o eliminación.

## API

Endpoint disponible:

POST /api/becas/evaluar

Permite evaluar una solicitud y retorna el puntaje y resultado preliminar.

## Autor

Karla Carrasco
