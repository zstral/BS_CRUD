# API CRUD Básica en .NET

Esta es una API CRUD (Crear, Leer, Actualizar, Eliminar) simple construida con .NET y las Minimal APIs de ASP.NET Core. Utiliza una base de datos en memoria para el almacenamiento de datos, lo que facilita su ejecución y prueba sin necesidad de una base de datos externa.

## Características

*   **.NET:** Construido sobre la plataforma .NET.
*   **Minimal API:** Utiliza la nueva sintaxis de APIs mínimas para un código conciso y claro.
*   **Entity Framework Core:** Interactúa con la base de datos utilizando EF Core.
*   **Base de datos en memoria:** Almacena los datos en memoria, ideal para desarrollo y pruebas.
*   **Modelo Básico:** Un modelo simple `Item` con `Id`, `Name`, y `Description`.

## Cómo Empezar

### Prerrequisitos

*   SDK de .NET 9.0

### Ejecutar la Aplicación

1.  Clona el repositorio:
    ```bash
    git clone <URL-del-repositorio>
    ```
2.  Navega al directorio del proyecto:
    ```bash
    cd BS_CRUD
    ```
3.  Ejecuta la aplicación:
    ```bash
    dotnet run
    ```
4.  La API estará disponible en la dirección que se muestre en la consola (normalmente algo como `http://localhost:5000`).

## Endpoints de la API

La API proporciona los siguientes endpoints para gestionar los artículos:

*   `GET /allitems`: Obtiene una lista de todos los artículos.
*   `GET /item/{id}`: Obtiene un artículo específico por su `Id`.
*   `POST /item`: Crea un nuevo artículo. El cuerpo de la solicitud debe contener los datos del artículo en formato JSON.
    ```json
    {
        "name": "Nombre del Artículo",
        "description": "Descripción del Artículo"
    }
    ```
*   `PUT /item/{id}`: Actualiza un artículo existente. El cuerpo de la solicitud debe contener los nuevos datos del artículo.
*   `DELETE /item/{id}`: Elimina un artículo específico por su `Id`.

También se integra Swagger para la documentación y prueba de la API, accesible en la ruta `/swagger` cuando la aplicación se ejecuta en el entorno de desarrollo.

## Estructura del Proyecto

*   `Program.cs`: El punto de entrada principal de la aplicación, donde se configura la API.
*   `Data/CrudDb.cs`: El contexto de la base de datos de Entity Framework Core.
*   `Models/Item.cs`: El modelo de datos para los artículos en la base de datos.
*   `Properties/launchSettings.json`: Configuración para ejecutar el proyecto.
