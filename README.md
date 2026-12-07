# Movie Library

A full-stack movie library application built with ASP.NET Core Web API and React. The application supports user authentication, role-based authorization, movie management, publishing, and movie comments.

## Technologies

### Backend
- C#
- ASP.NET Core Web API (.NET 10)
- Entity Framework Core
- Microsoft SQL Server
- ASP.NET Core Identity
- JWT Authentication
- Refresh Tokens
- AutoMapper
- FluentValidation
- Swagger / OpenAPI

### Frontend
- React
- JavaScript
- CSS
- Fetch API
- Vite

## Project Structure

```text
MovieLibrary/
│
├── Bll/                    # Business Logic Layer
│   ├── DTO/
│   └── Service/
│
├── DLL/                    # Data Access Layer
│   ├── Context/
│   ├── Migrations/
│   └── Repository/
│
├── Domain/                 # Domain models
│   └── Models/
│
├── UI/                     # ASP.NET Core Web API
│   ├── Contracts/
│   ├── Controllers/
│   ├── MapperProfile/
│   └── Validators/
│
├── client/                 # React frontend
│   ├── src/
│   │   ├── components/
│   │   ├── services/
│   │   ├── App.jsx
│   │   └── App.css
│   └── package.json
│
└── UI.slnx
```

## Features

### Authentication and Authorization
- User registration and login
- JWT access token authentication
- Refresh token support
- Password management
- Role-based authorization
- Roles: Admin, Manager, and User

### Movie Management
- Create, retrieve, update, and delete movies
- Movie information includes name, description, release year, genre, director, country, keywords, poster URL, and movie URL
- Movie publishing and unpublishing
- Published movies are available for public viewing
- Managers and administrators can manage movie publishing according to authorization policies
- Administrators have permission to delete movies

### Movie Comments
- Create and retrieve movie comments
- Update and delete comments
- Multiple comments per movie
- Automatic comment timestamps
- Authenticated access to comment functionality

### Frontend
- User login and logout
- Movie list retrieved from the backend API
- Movie posters and descriptions
- Add movie interface
- Movie list updates based on API responses

## Architecture

The backend follows a layered architecture:

- **UI** — API controllers, request/response contracts, validators, and dependency injection.
- **BLL** — business logic, services, and DTOs.
- **DLL** — database context, Entity Framework Core migrations, and repositories.
- **Domain** — application domain models.

Controllers communicate with business services through interfaces. Services use repositories to access the database. AutoMapper handles object mapping between domain models, DTOs, and API contracts.

Dependencies are registered through ASP.NET Core Dependency Injection.

## Requirements

Before running the project, install:

- .NET 10 SDK
- Node.js and npm
- Microsoft SQL Server or SQL Server LocalDB
- Visual Studio or another C# IDE

## Installation and Setup

### 1. Clone the repository

```bash
git clone https://github.com/Amber-XD/ASP_HW_13-MovieLibrary-.git
cd ASP_HW_13-MovieLibrary-
```

### 2. Configure the database

Configure the SQL Server connection string in `UI/appsettings.json`.

Example:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "YOUR_CONNECTION_STRING"
  }
}
```

Make sure the connection string matches the configuration used by the application's DbContext.

### 3. Configure JWT

Configure the JWT settings required by the application.

Do not commit real passwords, secret keys, or production credentials to GitHub.

### 4. Apply database migrations

Open the Package Manager Console in Visual Studio and select the project containing the migrations.

Run:

```powershell
Update-Database
```

### 5. Run the backend

Set `UI` as the startup project in Visual Studio and run the application.

The API and Swagger documentation will be available at the configured HTTPS address.

### 6. Run the frontend

Open a terminal in the `client` directory:

```bash
cd client
npm install
npm run dev
```

Open the local URL displayed by Vite in your browser.

Make sure the frontend API base URL matches the backend address.

## API Functionality

### Authentication

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/Auth/register` | Register a new user |
| POST | `/api/Auth/login` | Log in |

### Movies

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/Movie` | Retrieve available movies |
| GET | `/api/Movie/{id}` | Retrieve a movie by ID |
| POST | `/api/Movie` | Create a movie |
| PUT | `/api/Movie/{id}` | Update a movie |
| DELETE | `/api/Movie/{id}` | Delete a movie |
| PATCH | `/api/Movie/{id}/publish` | Publish a movie |
| PATCH | `/api/Movie/{id}/unpublish` | Unpublish a movie |

### Movie Comments

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/movies/{movieId}/comments` | Retrieve comments |
| POST | `/api/movies/{movieId}/comments` | Create a comment |
| PUT | `/api/movies/{movieId}/comments/{id}` | Update a comment |
| DELETE | `/api/movies/{movieId}/comments/{id}` | Delete a comment |

Access to endpoints is controlled by authentication and authorization policies.

## Validation and Mapping

- FluentValidation validates incoming API requests.
- AutoMapper maps between domain models, DTOs, and request/response contracts.
- Validation covers required fields, string lengths, release year ranges, and URL formats.
- The API returns appropriate HTTP status codes for validation errors and missing resources.

## Testing

The API was tested using Swagger.

Verified functionality includes:

- User authentication
- Movie CRUD operations
- Movie publishing and unpublishing
- Movie retrieval from the database
- Movie comment operations
- Request validation
- Role-based authorization
- React integration with the backend API
- Retrieving and displaying 10 movies in the frontend

## Author

Created as a full-stack web development project.
