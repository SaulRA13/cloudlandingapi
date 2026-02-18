# API de Contenido para Página de Aterrizaje con .NET

## Visión General

Este proyecto es un backend robusto y escalable desarrollado en C# con ASP.NET Core. Su propósito principal es servir como una API para gestionar el contenido de una página de aterrizaje dinámica. La aplicación está diseñada para ser desplegada fácilmente y utiliza Cloud Firestore como su base de datos NoSQL para una gestión de datos flexible y en tiempo real.

La seguridad es un pilar fundamental, implementando un sistema de autenticación basado en JSON Web Tokens (JWT) para proteger los endpoints que modifican el contenido.

## Características Principales

*   **Backend con .NET**: Construido sobre la sólida y performante plataforma de ASP.NET Core.
*   **Base de Datos NoSQL**: Integración nativa con **Google Cloud Firestore** para almacenar y gestionar el contenido de la página y los datos de los usuarios.
*   **Autenticación Segura con JWT**: Endpoints protegidos mediante un sistema de registro y login que genera tokens JWT, asegurando que solo usuarios autorizados puedan realizar cambios.
*   **API RESTful**: Un conjunto de endpoints claros y bien definidos para interactuar con la aplicación.
*   **Servicios Desacoplados**: La lógica de negocio y el acceso a datos están separados en servicios (`FirestoreService`, `AuthService`), promoviendo un código más limpio y mantenible.

## API Endpoints

A continuación se detalla cada uno de los endpoints disponibles en la API.

---

### Autenticación

#### 1. Registrar un Nuevo Usuario

*   **Endpoint**: `POST /api/auth/register`
*   **Método**: `POST`
*   **Descripción**: Crea un nuevo usuario en la base de datos. La contraseña se almacena de forma segura como un hash.
*   **Autenticación**: No requerida.
*   **Body (JSON)**:
    ```json
    {
      "username": "nombre_de_usuario",
      "password": "tu_contraseña"
    }
    ```
*   **Respuesta Exitosa (200 OK)**:
    ```json
    {
      "message": "User registered successfully"
    }
    ```

#### 2. Iniciar Sesión

*   **Endpoint**: `POST /api/auth/login`
*   **Método**: `POST`
*   **Descripción**: Autentica a un usuario con su nombre de usuario y contraseña. Si las credenciales son válidas, devuelve un token JWT.
*   **Autenticación**: No requerida.
*   **Body (JSON)**:
    ```json
    {
      "username": "nombre_de_usuario",
      "password": "tu_contraseña"
    }
    ```
*   **Respuesta Exitosa (200 OK)**:
    ```json
    {
      "token": "ey...",
      "expires": "2023-10-28T10:00:00Z"
    }
    ```

---

### Contenido

#### 3. Obtener Contenido de la Página

*   **Endpoint**: `GET /api/content`
*   **Método**: `GET`
*   **Descripción**: Devuelve el contenido actual de la página de aterrizaje almacenado en Firestore. Es un endpoint público.
*   **Autenticación**: No requerida.
*   **Respuesta Exitosa (200 OK)**:
    *Devuelve un objeto JSON con el contenido dinámico. La estructura puede variar.*
    ```json
    {
      "title": "Bienvenido a Nuestra Página",
      "mainText": "Este es un texto que viene desde la API.",
      "showButton": true
    }
    ```

#### 4. Actualizar Contenido de la Página

*   **Endpoint**: `PUT /api/content`
*   **Método**: `PUT`
*   **Descripción**: Modifica y actualiza el contenido de la página de aterrizaje. Solo los usuarios autenticados pueden acceder.
*   **Autenticación**: **Requerida (Bearer Token)**.
*   **Headers**:
    *   `Authorization`: `Bearer <tu_token_jwt>`
*   **Body (JSON)**:
    *El body puede contener cualquier par clave-valor que se desee añadir o modificar.*
    ```json
    {
      "title": "¡Un Título Nuevo y Actualizado!",
      "footerText": "© 2024 Mi Empresa"
    }
    ```
*   **Respuesta Exitosa (200 OK)**:
    ```json
    {
      "message": "Content updated successfully"
    }
    ```
