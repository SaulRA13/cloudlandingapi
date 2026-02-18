# Blueprint: API de Contenido para Página de Aterrizaje

## Visión General

Este proyecto consiste en la creación de un backend utilizando C# y .NET para una aplicación web. El backend es una API web de ASP.NET Core diseñada para ser desplegada como un servicio serverless en Google Cloud Run. La API gestiona el contenido de una página de aterrizaje y utiliza Cloud Firestore como su base de datos principal. La autenticación se maneja a través de un sistema de registro e inicio de sesión basado en JWT, con los datos de los usuarios almacenados de forma segura en Firestore.

## Componentes y Funcionalidades Implementadas

- **API de Contenido (`GET /api/content`)**: Un endpoint público que devuelve el contenido de la página de aterrizaje desde la colección `content` en Firestore.
- **API de Actualización de Contenido (`PUT /api/content`)**: Un endpoint protegido por JWT que permite a los administradores modificar el contenido de la página.
- **Base de Datos NoSQL**: Integración completa con Cloud Firestore para el almacenamiento de datos de contenido y de usuarios.
- **Servicio de Base de Datos (`FirestoreService`)**: Una clase de servicio dedicada que centraliza toda la lógica de interacción con Firestore.
- **Configuración de Proyecto**: La aplicación está configurada para conectarse al proyecto de Firebase/Google Cloud especificado (`studio-2660197431-22495`).
- **Autenticación JWT**: Configuración de la generación y validación de JSON Web Tokens para proteger endpoints.

---

## Plan Actual: Refactor de Autenticación con Firestore

La tarea actual es migrar el sistema de autenticación, que anteriormente dependía de variables de entorno estáticas, a un sistema dinámico basado en Firestore. Esto permitirá el registro de múltiples usuarios y un inicio de sesión seguro.

### Pasos a Seguir:

1.  **Modelo de Usuario**:
    *   Crear un nuevo modelo `User.cs` que defina la estructura de los datos de un usuario en Firestore, incluyendo `Username` y un `PasswordHash` para almacenar la contraseña de forma segura.

2.  **Servicio de Base de Datos (`FirestoreService`)**:
    *   Extender el `FirestoreService` para incluir métodos que gestionen usuarios:
        *   `GetUserByUsernameAsync(string username)`: Para buscar un usuario por su nombre.
        *   `RegisterUserAsync(User user)`: Para añadir un nuevo usuario a la colección `users` en Firestore.

3.  **Hashing de Contraseñas**:
    *   Integrar una librería de hashing de contraseñas (`BCrypt.Net-Next`) para asegurar que las contraseñas nunca se guarden en texto plano.
    *   Añadir el paquete NuGet correspondiente al proyecto.

4.  **Controlador de Autenticación (`AuthController`)**:
    *   **Endpoint de Registro (`POST /api/auth/register`)**:
        *   Crear un nuevo endpoint que acepte un nombre de usuario y una contraseña.
        *   Verificará si el usuario ya existe usando `GetUserByUsernameAsync`.
        *   Hará un hash de la contraseña.
        *   Guardará el nuevo usuario en Firestore usando `RegisterUserAsync`.
    *   **Endpoint de Inicio de Sesión (`POST /api/auth/login`)**:
        *   Modificar el endpoint existente.
        *   Buscará al usuario por su nombre de usuario.
        *   Verificará la contraseña proporcionada contra el hash almacenado usando BCrypt.
        *   Si la verificación es exitosa, generará y devolverá un token JWT.
        *   Si no, devolverá un error `Unauthorized`.
