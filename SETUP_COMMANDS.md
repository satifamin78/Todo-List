# Setup Commands

This document provides the exact commands to create the projects from scratch, in case you need to regenerate them.

## Backend Setup Commands

```bash
# Create the backend project
cd backend
dotnet new webapi -n TodoApi -f net8.0

# Add test project
dotnet new xunit -n TodoApi.Tests -f net8.0
dotnet sln add TodoApi.Tests/TodoApi.Tests.csproj

# Add test dependencies
cd TodoApi.Tests
dotnet add package Moq --version 4.20.69
dotnet add package Microsoft.Extensions.Logging.Abstractions --version 8.0.0
cd ..

# Restore packages
dotnet restore

# Build
dotnet build

# Run tests
dotnet test
```

**Note:** After running these commands, you would need to:
1. Delete the default `WeatherForecast` files
2. Add the custom code files (Controllers, Services, Repositories, DTOs, Models)
3. Update `Program.cs` with CORS and dependency injection
4. Update `TodoApi.csproj` if needed

## Frontend Setup Commands

```bash
# Create Angular project (if Angular CLI is installed globally)
ng new todo-frontend --routing=false --style=css --skip-git

# Or create manually with npm
cd frontend
npm init -y

# Install Angular dependencies
npm install @angular/core@^17.0.0 @angular/common@^17.0.0 @angular/compiler@^17.0.0 \
  @angular/platform-browser@^17.0.0 @angular/platform-browser-dynamic@^17.0.0 \
  @angular/router@^17.0.0 @angular/forms@^17.0.0 @angular/animations@^17.0.0 \
  rxjs@~7.8.0 zone.js@~0.14.2 tslib@^2.3.0

# Install dev dependencies
npm install --save-dev @angular-devkit/build-angular@^17.0.0 @angular/cli@^17.0.0 \
  @angular/compiler-cli@^17.0.0 typescript@~5.2.2 \
  @types/jasmine@~5.1.0 jasmine-core@~5.1.0 karma@~6.4.0 \
  karma-chrome-launcher@~3.2.0 karma-coverage@~2.2.0 \
  karma-jasmine@~5.1.0 karma-jasmine-html-reporter@~2.1.0

# Install Angular CLI globally (if not already installed)
npm install -g @angular/cli@^17.0.0
```

**Note:** The project structure has been created manually with all necessary files. You can use `npm install` in the frontend directory to install dependencies.

## Quick Start (Using Existing Structure)

Since the projects are already created, you can simply:

### Backend
```bash
cd backend
dotnet restore
dotnet run
```

### Frontend
```bash
cd frontend
npm install
npm start
```

## Verification

After setup, verify:

1. **Backend**: Navigate to `https://localhost:5001/swagger` - should show Swagger UI
2. **Frontend**: Navigate to `http://localhost:4200` - should show the Todo app
3. **Tests**: 
   - Backend: `cd backend && dotnet test`
   - Frontend: `cd frontend && npm test`

