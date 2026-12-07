# Movie Library

A full-stack Movie Library application built with **ASP.NET Core Web API** and **React**. The project provides user authentication, role-based authorization, movie management, publishing functionality, and comments.

## Technologies

### Backend
- C# / .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- ASP.NET Core Identity
- JWT Authentication
- AutoMapper
- FluentValidation
- Swagger / OpenAPI

### Frontend
- React
- JavaScript
- CSS
- Vite
- Fetch API

## Features

### Authentication and Authorization
- User registration and login
- JWT-based authentication
- Role-based authorization
- Support for three main roles:
  - **Admin** — full administrative access
  - **Manager** — movie management and publishing permissions
  - **User** — access to published movies and authenticated user functionality

### Movie Management
- Create, read, update, and delete movies
- Retrieve movie details by ID
- Publish and unpublish movies
- Newly created movies are unpublished by default
- Published movies are publicly accessible
- Administrators and managers can access movie management functionality according to their permissions

### Comments
- Authenticated users can add comments to movies
- Retrieve comments
- Delete comments according to authorization rules
- Input validation

### Frontend
- React-based user interface
- Login and authentication
- Movie list retrieved from the backend API
- Movie cards with posters and descriptions
- Movie information display
- Add Film interface

## Project Structure

```text
MovieLibrary/
│
├── Bll/
│   ├── Services/
│   ├── Interfaces/
│   └── ...
│
├── DLL/
│   ├── Repositories/
│   ├── Interfaces/
│   ├── Data/
│   └── ...
│
├── Domain/
│   ├── Entities/
│   └── ...
│
├── UI/
│   ├── Controllers/
│   ├── Contracts/
│   ├── Validators/
│   ├── ...
│   └── Program.cs
│
└── client/
    ├── src/
    ├── public/
    ├── package.json
    └── ...
```

### Architecture

The backend follows a layered architecture:

- **Domain** — contains the application's core entities and domain models.
- **DLL** — handles database access, Entity Framework Core, and repositories.
- **Bll** — contains business logic and application services.
- **UI** — provides API controllers, request/response contracts, validation, authentication configuration, and application startup.
- **client** — contains the React frontend.

## Getting Started

### Prerequisites

Make sure you have installed:

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [SQL Server](https://www.microsoft.com/en-us/sql-server)
- [Node.js](https://nodejs.org/)
- Git

### 1. Clone the Repository

```bash
git clone https://github.com/Amber-XD/ASP_HW_13-MovieLibrary-.git
cd ASP_HW_13-MovieLibrary-
```

### 2. Configure the Backend

Configure the database connection string and JWT settings in the backend configuration.

Make sure your SQL Server instance is available and the connection string matches your local environment.

Do not commit passwords, JWT secrets, or other sensitive configuration values to the repository.

### 3. Apply Database Migrations

Open the solution in Visual Studio and make sure the **UI** project is selected as the startup project.

Apply the existing Entity Framework Core migrations using the Package Manager Console:

```powershell
Update-Database
```

### 4. Run the Backend

Start the ASP.NET Core Web API project:

```bash
dotnet run --project UI
```

The API is configured to run at:

```text
https://localhost:7178
```

Swagger / OpenAPI documentation is available at:

```text
https://localhost:7178/swagger
```

### 5. Run the Frontend

Open a separate terminal:

```bash
cd client
npm install
npm run dev
```

Vite will display the local frontend URL in the terminal. Open that address in your browser.

## API Overview

The API is organized around the following functionality:

| Area | Functionality |
|---|---|
| Authentication | Registration and login |
| Movies | Retrieve, create, update, and delete movies |
| Publishing | Publish and unpublish movies |
| Comments | Create, retrieve, and delete comments |
| User Profile | Retrieve authenticated user information |

### Movie Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/Movie` | Retrieve available movies |
| GET | `/api/Movie/{id}` | Retrieve a movie by ID |
| POST | `/api/Movie` | Create a movie |
| PUT | `/api/Movie/{id}` | Update a movie |
| DELETE | `/api/Movie/{id}` | Delete a movie |
| PATCH | `/api/Movie/{id}/publish` | Publish a movie |
| PATCH | `/api/Movie/{id}/unpublish` | Unpublish a movie |

Some endpoints require authentication and specific roles or permissions.

For the complete list of available endpoints and their request/response formats, refer to the Swagger documentation.

## Validation and Mapping

The project uses:

- **FluentValidation** to validate incoming requests.
- **AutoMapper** to map between entities and DTOs.
- Request and response contracts to separate API models from internal application entities.

## Database

The application uses SQL Server with Entity Framework Core.

The database stores:
- Users and roles
- Movies
- Movie comments

The project also includes movie data seeding for development and testing.

## Testing

The application was tested using Swagger and the React frontend.

Verified functionality includes:

- User authentication
- Role-based access
- Movie CRUD operations
- Publishing and unpublishing movies
- Comment functionality
- Retrieving movies from the API in React
- Displaying seeded movies in the frontend

The development database contains 10 seeded movies.

## Author

**Amber-XD**

GitHub: [https://github.com/Amber-XD](https://github.com/Amber-XD)
