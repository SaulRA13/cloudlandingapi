# Blueprint: API de Contenido para Página de Aterrizaje

## Visión General

Este proyecto consiste en la creación de un backend utilizando C# y .NET 10 para una aplicación web. El backend será una API web de ASP.NET Core diseñada para ser desplegada como un servicio serverless en Google Cloud Run. La API gestionará el contenido de una página de aterrizaje y estará equipada con un sistema de autenticación basado en JWT para proteger las rutas de modificación de contenido.

## Componentes Clave

- **API de Contenido**: Un endpoint público que devuelve el contenido de la página de aterrizaje.
- **API de Autenticación**: Un endpoint que permite a los administradores iniciar sesión y obtener un token JWT.
- **API de Actualización de Contenido**: Un endpoint protegido que permite a los administradores modificar el contenido de la página de aterrizaje.

## Estructura del Proyecto

El proyecto seguirá una estructura estándar de ASP.NET Core, con controladores para gestionar las rutas de la API, un archivo `content.json` para la persistencia de datos y un `Dockerfile` para la contenedorización de la aplicación.

## Pasos de Implementación

1. **Crear `content.json`**: Definir la estructura inicial del contenido de la página de aterrizaje.
2. **Crear `Dockerfile`**: Definir el entorno contenedorizado para la aplicación.
3. **Crear `package.json`**: Declarar los metadatos y dependencias del proyecto.
4. **Crear `ContentController.cs`**: Implementar la lógica para el endpoint `/api/content`.
5. **Crear `AuthController.cs`**: Implementar la lógica para el endpoint `/api/auth/login`.
6. **Actualizar `Program.cs`**: Integrar los nuevos servicios y configuraciones en la aplicación.
7. **Instalar Dependencias**: Añadir los paquetes NuGet necesarios para la autenticación JWT.
