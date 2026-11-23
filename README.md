# Movie Library

A full-stack web application for managing a personal movie collection. Users can register, log in, manage their movies, and add comments to individual movies.

## Technologies

### Backend
- C#
- ASP.NET Core Web API
- Entity Framework Core
- Microsoft SQL Server
- ASP.NET Core Identity
- JWT Authentication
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
├── Bll/                # Business Logic Layer
│   ├── DTO/
│   └── Service/
│
├── DLL/                # Data Access Layer
│   ├── Context/
│   └── Repository/
│
├── Domain/             # Domain models
│
├── UI/                 # ASP.NET Core Web API
│   ├── Contracts/
│   ├── Controllers/
│   ├── MapperProfile/
│   └── Validators/
│
├── client/             # React frontend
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

- User registration and login
- JWT-based authentication
- Secure, authenticated API endpoints
- Managing a personal movie collection
- Creating, retrieving, updating, and deleting movies
- Movie information: name, description, release year, genre, director, country, keywords, poster URL, and movie URL
- Adding, retrieving, updating, and deleting movie comments
- Each movie can have multiple comments
- Automatic comment creation timestamps
- FluentValidation for request validation
- AutoMapper for object mapping
- Data persistence using SQL Server
- Layered architecture with controllers, services, repositories, and interfaces

## Architecture

The backend follows a layered architecture:

- **UI** — API controllers, request/response contracts, validators, and dependency injection.
- **BLL** — business logic, services, and DTOs.
- **DLL** — database context and repositories responsible for data access.
- **Domain** — application domain models.

Controllers communicate with business services through interfaces. Services use repositories to access the database. Dependencies are registered through ASP.NET Core Dependency Injection.

## Requirements

Before running the project, make sure you have installed:

- .NET SDK
- Node.js and npm
- Microsoft SQL Server
- Visual Studio or another C# IDE

## Installation and Setup

### 1. Clone the repository

```bash
git clone https://github.com/Amber-XD/ASP_HW_12-MovieLibrary-.git
cd MovieLibrary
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

Add the JWT settings required by the application to `UI/appsettings.json`.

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

## API Functionality

### Authentication

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/Auth/register` | Register a new user |
| POST | `/api/Auth/login` | Log in |

### Movies

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/Movie` | Get the authenticated user's movies |
| GET | `/api/Movie/{id}` | Get a movie by ID |
| POST | `/api/Movie` | Create a movie |
| PUT | `/api/Movie/{id}` | Update a movie |
| DELETE | `/api/Movie/{id}` | Delete a movie |

### Movie Comments

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/movies/{movieId}/comments` | Get comments for a movie |
| POST | `/api/movies/{movieId}/comments` | Create a comment |
| PUT | `/api/movies/{movieId}/comments/{id}` | Update a comment |
| DELETE | `/api/movies/{movieId}/comments/{id}` | Delete a comment |

Movie and comment endpoints require JWT authentication.

## Validation

FluentValidation is used to validate incoming requests.

Validation includes:

- Required movie fields
- String length restrictions
- Valid release year range
- Valid HTTP/HTTPS URLs
- Required comment author name and text
- Maximum comment text length of 2000 characters

The API returns appropriate HTTP status codes for validation errors and missing resources.

## Authentication

After a successful login, the backend returns an access token.

The frontend sends this token in the `Authorization` header:

```http
Authorization: Bearer YOUR_ACCESS_TOKEN
```

## Testing

The API was tested using Swagger.

Verified scenarios include:

- Movie CRUD operations
- Movie creation and retrieval with the new fields
- Movie update and deletion
- Movie comment CRUD operations
- Comment creation timestamps generated by the server
- Validation of invalid movie and comment requests
- Handling of nonexistent movies and comments
- HTTP status codes for successful and unsuccessful requests

All performed Swagger tests passed successfully.

## Author

Created as a full-stack web development project.
