# Todo List Application

A simple full-stack TODO list application built with Angular frontend and .NET Web API backend.

## Prerequisites

- **.NET SDK 8.0** or later ([Download](https://dotnet.microsoft.com/download))
- **Node.js** 18.x or later ([Download](https://nodejs.org/))
- **npm** (comes with Node.js) or **yarn**

## Project Structure

```
/
├── backend/          # ASP.NET Core Web API
│   ├── Controllers/  # API controllers
│   ├── Services/     # Business logic layer
│   ├── Repositories/ # Data access layer (in-memory)
│   ├── DTOs/         # Data transfer objects
│   ├── Models/       # Domain models
│   └── TodoApi.Tests/ # Unit tests
│
└── frontend/         # Angular application
    └── src/
        └── app/      # Angular components, services, models
```

## Getting Started

### Backend Setup

1. Navigate to the backend directory:
   ```bash
   cd backend
   ```

2. Restore dependencies:
   ```bash
   dotnet restore
   ```

3. Run the API:
   ```bash
   dotnet run
   ```

   The API will be available at:
   - HTTP: `http://localhost:5000`
   - HTTPS: `https://localhost:5001`
   - Swagger UI: `https://localhost:5001/swagger`

### Frontend Setup

1. Navigate to the frontend directory:
   ```bash
   cd frontend
   ```

2. Install dependencies:
   ```bash
   npm install
   ```

3. Start the development server:
   ```bash
   npm start
   ```

   The application will be available at `http://localhost:4200`

   **Note:** Make sure the backend is running before starting the frontend, as the frontend will attempt to connect to the API.

## API Endpoints

Base URL: `http://localhost:5000/api/todos`

- **GET /api/todos**
  - Returns all todo items
  - Response: `200 OK` with array of `TodoItem`

- **POST /api/todos**
  - Creates a new todo item
  - Request body: `{ "title": "string" }`
  - Response: `201 Created` with created `TodoItem`

- **DELETE /api/todos/{id}**
  - Deletes a todo item by ID
  - Response: `204 No Content` if deleted, `404 Not Found` if not found

### TodoItem Model

```json
{
  "id": "string (GUID)",
  "title": "string (1-200 characters)",
  "createdAt": "ISO 8601 datetime string"
}
```

## Running Tests

### Backend Tests

From the `backend` directory:

```bash
dotnet test
```

This will run all unit tests in the `TodoApi.Tests` project.

### Frontend Tests

From the `frontend` directory:

```bash
npm test
```

This will run the Angular unit tests using Karma and Jasmine.

## Features

- ✅ View all todos
- ✅ Add new todos
- ✅ Delete todos
- ✅ Input validation (frontend and backend)
- ✅ Error handling
- ✅ Loading states
- ✅ Clean, modern UI

## Architecture

### Backend

The backend follows clean architecture principles:

- **Controllers**: Handle HTTP requests/responses
- **Services**: Business logic layer
- **Repositories**: Data access abstraction (in-memory implementation)
- **DTOs**: Data transfer objects with validation
- **Models**: Domain entities

### Frontend

The frontend uses Angular standalone components:

- **Components**: UI components (`AppComponent`)
- **Services**: API communication (`TodoService`)
- **Models**: TypeScript interfaces for type safety

## Data Storage

The application uses **in-memory storage** on the backend. All data is stored in a thread-safe `ConcurrentDictionary` and will be lost when the server restarts.

## CORS Configuration

The backend is configured to allow requests from `http://localhost:4200` (Angular dev server). This is configured in `Program.cs`.

## Development Notes

- The backend uses Swagger/OpenAPI for API documentation (available at `/swagger` in development)
- Both projects include comprehensive unit tests
- The frontend includes error handling and loading states
- Input validation is implemented on both frontend and backend

## Troubleshooting

### Backend won't start
- Ensure .NET SDK 8.0+ is installed: `dotnet --version`
- Check that port 5000/5001 is not in use

### Frontend can't connect to backend
- Ensure the backend is running first
- Check that the API URL in `todo.service.ts` matches your backend URL
- Verify CORS is configured correctly

### Tests fail
- Ensure all dependencies are installed (`dotnet restore` and `npm install`)
- For frontend tests, ensure Chrome/Chromium is installed (required by Karma)

