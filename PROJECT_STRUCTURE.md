# Project Structure

```
ToDo List/
├── .gitignore
├── README.md
├── PROJECT_STRUCTURE.md
│
├── backend/
│   ├── .gitignore
│   ├── TodoApi.sln
│   ├── TodoApi.csproj
│   ├── Program.cs
│   ├── Properties/
│   │   └── launchSettings.json
│   ├── Controllers/
│   │   └── TodosController.cs
│   ├── Services/
│   │   ├── ITodoService.cs
│   │   └── TodoService.cs
│   ├── Repositories/
│   │   ├── ITodoRepository.cs
│   │   └── InMemoryTodoRepository.cs
│   ├── DTOs/
│   │   └── CreateTodoDto.cs
│   ├── Models/
│   │   └── TodoItem.cs
│   └── TodoApi.Tests/
│       ├── TodoApi.Tests.csproj
│       ├── Services/
│       │   └── TodoServiceTests.cs
│       └── Repositories/
│           └── InMemoryTodoRepositoryTests.cs
│
└── frontend/
    ├── .gitignore
    ├── .editorconfig
    ├── package.json
    ├── angular.json
    ├── tsconfig.json
    ├── tsconfig.app.json
    ├── tsconfig.spec.json
    ├── karma.conf.js
    ├── src/
    │   ├── index.html
    │   ├── main.ts
    │   ├── styles.css
    │   ├── favicon.ico
    │   └── app/
    │       ├── app.component.ts
    │       ├── app.component.html
    │       ├── app.component.css
    │       ├── app.component.spec.ts
    │       ├── models/
    │       │   └── todo-item.model.ts
    │       └── services/
    │           ├── todo.service.ts
    │           └── todo.service.spec.ts
    └── node_modules/ (generated after npm install)
```

## File Count Summary

- **Backend**: 13 C# files + 3 project/config files
- **Frontend**: 8 TypeScript files + 6 config files + 2 HTML/CSS files
- **Tests**: 3 test files (2 backend, 1 frontend component, 1 frontend service)

## Key Files

### Backend
- `Program.cs` - Application entry point, dependency injection, CORS, Swagger
- `Controllers/TodosController.cs` - REST API endpoints
- `Services/TodoService.cs` - Business logic
- `Repositories/InMemoryTodoRepository.cs` - Thread-safe in-memory storage
- `DTOs/CreateTodoDto.cs` - Request validation
- `Models/TodoItem.cs` - Domain model

### Frontend
- `src/main.ts` - Application bootstrap
- `src/app/app.component.ts` - Main component with UI logic
- `src/app/app.component.html` - Template
- `src/app/services/todo.service.ts` - HTTP client service
- `src/app/models/todo-item.model.ts` - TypeScript interface

### Tests
- `backend/TodoApi.Tests/Services/TodoServiceTests.cs` - Service layer tests
- `backend/TodoApi.Tests/Repositories/InMemoryTodoRepositoryTests.cs` - Repository tests
- `frontend/src/app/app.component.spec.ts` - Component tests
- `frontend/src/app/services/todo.service.spec.ts` - Service tests

