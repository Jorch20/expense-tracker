# expense-tracker
Expense Tracker built with .NET 8, React, JWT Authentication, SQL Server and Clean Architecture.

# GenAI Assisted Development

# User Story

As a registered user,

I want to securely manage my personal expenses,

So that I can track how much money I spend over time.

## Acceptance Criteria

### Authentication

* Users can register with an email and password.
* Users can log in using their credentials.
* Authentication is handled using JWT tokens.
* Protected endpoints require authentication.

### Expense Management

* Users can create expenses.
* Users can view their own expenses.
* Users can update their own expenses.
* Users can delete their own expenses.
* Users cannot access or modify expenses belonging to other users.

### Business Rules

* Expense amount must be greater than zero.
* Description is required.
* Expense dates cannot be in the future.

### User Interface

* Users can manage expenses through a responsive web application.
* Authentication and expense management workflows are accessible from desktop and mobile devices.


## Prompt #1 - Initial Solution Design

I need to build a .NET 8 technical assessment following Clean Architecture principles.

Requirements:

* ASP.NET Web API
* CRUD operations
* User registration and login
* JWT authentication
* SQL Server database
* No Entity Framework
* No Dapper
* No MediatR
* Unit tests
* React frontend

Please propose:

1. Solution structure
2. Project organization
3. Folder hierarchy
4. Project references following Clean Architecture principles
5. Initial dotnet CLI commands to create the solution and projects

### AI Recommendation

The AI suggested organizing the solution into:

* ExpenseTracker.Api
* ExpenseTracker.Application
* ExpenseTracker.Domain
* ExpenseTracker.Infrastructure
* ExpenseTracker.UnitTests

Additional folders:

* frontend
* database
* docker

This structure was selected because it provides clear separation of concerns and follows Clean Architecture principles.

### Executed Commands

#### Solution Creation

```bash
dotnet new sln -n ExpenseTracker
```

#### Create Folders

```bash
mkdir src
mkdir tests
mkdir frontend
mkdir database
mkdir docker
```

#### Create Projects

```bash
dotnet new classlib -n ExpenseTracker.Domain -o src/ExpenseTracker.Domain

dotnet new classlib -n ExpenseTracker.Application -o src/ExpenseTracker.Application

dotnet new classlib -n ExpenseTracker.Infrastructure -o src/ExpenseTracker.Infrastructure

dotnet new webapi -n ExpenseTracker.Api -o src/ExpenseTracker.Api

dotnet new xunit -n ExpenseTracker.UnitTests -o tests/ExpenseTracker.UnitTests
```

#### Add Projects to Solution

```bash
dotnet sln add src/ExpenseTracker.Domain/ExpenseTracker.Domain.csproj

dotnet sln add src/ExpenseTracker.Application/ExpenseTracker.Application.csproj

dotnet sln add src/ExpenseTracker.Infrastructure/ExpenseTracker.Infrastructure.csproj

dotnet sln add src/ExpenseTracker.Api/ExpenseTracker.Api.csproj

dotnet sln add tests/ExpenseTracker.UnitTests/ExpenseTracker.UnitTests.csproj
```

### Final Project References

```text
Api
 ├── Application
 └── Infrastructure

Application
 └── Domain

Infrastructure
 └── Application
```

### Validation Performed

The generated architecture was manually reviewed before implementation.

The architecture was adjusted during development to ensure:

* Domain only contains business entities.
* Application contains use cases, DTOs and abstractions.
* Infrastructure contains technical implementations.
* API acts only as the presentation layer.
* Dependency flow follows Clean Architecture principles.

A clean build was executed after creating the projects and references to ensure the solution structure was valid.

---

## Prompt #2 - Domain Design

I am building an Expense Tracker application.

Create the initial domain model following Clean Architecture principles.

Requirements:

* User entity
* Expense entity
* Expense belongs to a User
* Keep domain layer independent from infrastructure

### Validation

The generated domain model was reviewed manually.

The Domain layer was intentionally kept simple and contains only business entities:

* User
* Expense

Technical concerns, repositories and authentication abstractions were moved outside of the Domain layer to maintain separation of concerns.

---

## Prompt #3 - Application Layer Design

Create the Application layer for an Expense Tracker API.

Requirements:

* Authentication DTOs
* Expense DTOs
* Service abstractions
* Repository abstractions
* Separation of concerns
* No infrastructure dependencies
* Business logic should be exposed through service interfaces

### Validation

The generated design was reviewed manually.

The Application layer contains:

* DTOs
* Service contracts
* Repository contracts
* Authentication contracts
* Application services

The Application layer defines what the system needs while remaining independent from infrastructure implementations.

---

## Prompt #4 - Database Design

Design a SQL Server schema for an Expense Tracker application.

Requirements:

* Users table
* Expenses table
* One-to-many relationship between Users and Expenses
* GUID primary keys
* Authentication support
* Suitable for ADO.NET repositories

### Validation

The generated schema was manually reviewed.

GUID primary keys were selected to simplify identifier generation.

A foreign key relationship was added between Expenses and Users.

The schema was intentionally kept simple to align with the project scope and facilitate repository implementation using ADO.NET.

---

## Prompt #5 - Package Selection

I am building a .NET 8 Expense Tracker application.

Recommend the minimum NuGet packages required for:

* SQL Server access using ADO.NET
* JWT Authentication
* Password hashing
* Unit testing with mocks

Avoid Entity Framework, Dapper, and MediatR.

### Installed Packages

```bash
dotnet add src/ExpenseTracker.Infrastructure package Microsoft.Data.SqlClient

dotnet add src/ExpenseTracker.Infrastructure package BCrypt.Net-Next

dotnet add src/ExpenseTracker.Api package Microsoft.AspNetCore.Authentication.JwtBearer --version 8.*

dotnet add tests/ExpenseTracker.UnitTests package Moq

dotnet add tests/ExpenseTracker.UnitTests package FluentAssertions
```

### Validation

The suggested packages were reviewed manually.

Microsoft.Data.SqlClient was selected for direct SQL Server access.

BCrypt.Net-Next was selected for password hashing.

JWT Bearer Authentication was selected for stateless authentication.

Moq and FluentAssertions were selected to simplify unit testing and improve test readability.

---

## Prompt #6 - Authentication Architecture

Create a JWT authentication architecture for a .NET 8 application.

Requirements:

* Password hashing using BCrypt
* JWT token generation
* UserId and Email claims
* 8-hour expiration
* Clean Architecture compliant
* Infrastructure implementation separated from abstractions

### Validation

The generated authentication design was reviewed manually.

Authentication abstractions were defined in the Application layer.

Infrastructure provides the concrete implementations:

* PasswordHasher
* JwtTokenGenerator

Password hashing was implemented using BCrypt rather than storing plain text passwords.

JWT claims were limited to the minimum required information.

Authentication concerns were isolated from business logic and persistence concerns.

---

## Prompt #7 - Repository Architecture

Create a repository architecture using ADO.NET and SQL Server following Clean Architecture principles.

Requirements:

* Repository contracts in the Application layer
* SQL Server implementations in Infrastructure
* Asynchronous operations
* Separation between abstractions and implementations

### Validation

The generated repository design was reviewed manually.

Repository contracts were placed in the Application layer because application services depend on repository abstractions.

Repository implementations were placed in Infrastructure because they depend on SQL Server and ADO.NET.

This allows the persistence implementation to be replaced without modifying business logic.

---

## Prompt #8 - Service Layer and Dependency Injection

Create the service layer and dependency injection configuration for a .NET 8 Expense Tracker application.

Requirements:

* Implement authentication business logic
* Register repositories and services using dependency injection
* Configure JWT authentication
* Configure authorization
* Keep business logic in the Application layer
* Keep technical implementations in Infrastructure
* Expose functionality through ASP.NET controllers

### Validation

The generated service layer and dependency injection configuration were reviewed manually.

The architecture was adjusted to maintain a clear separation of responsibilities:

* Domain contains business entities only.
* Application contains DTOs, contracts and business services.
* Infrastructure contains repository and authentication implementations.
* API contains controllers and application startup configuration.

Dependency injection was configured to resolve:

* IUserRepository
* IExpenseRepository
* IPasswordHasher
* IJwtTokenGenerator
* IAuthService

JWT authentication and authorization middleware were configured in Program.cs.

The following components were successfully implemented and integrated:

- SQL repositories
- Authentication infrastructure
- AuthService
- Dependency injection registration
- JWT authentication configuration

The application was executed successfully and Swagger launched correctly, confirming that startup configuration and dependency injection were valid.

The next phase consists of exposing authentication endpoints and validating the complete Register/Login flow against SQL Server.

## Prompt #9 - Authentication Endpoints

Create authentication endpoints for a .NET 8 Web API.

Requirements:

* Register endpoint
* Login endpoint
* BCrypt password hashing
* JWT token generation
* SQL Server persistence
* Swagger support

### Validation

The generated authentication endpoints were reviewed manually.

AuthController was implemented exposing Register and Login operations.

The complete authentication flow was validated end-to-end:

- User registration persisted data into SQL Server.
- Passwords were stored using BCrypt hashes.
- Login validated stored credentials.
- JWT tokens were generated successfully.
- Swagger was used to validate endpoint behavior.

The authentication workflow was successfully completed and verified.


## Prompt #10 - Expense Managemenr API

Create a complete CRUD API for managing expenses.

Requirements:

- Create expense
- Get expense by id
- Get user expenses
- Update expense
- Delete expense
- JWT authorization
- User ownership validation
- SQL Server persistence

### Validation

The generated expense management design was reviewed manually.

The complete CRUD workflow was implemented and validated using Swagger.

The following endpoints were successfully tested:

- GET /api/expenses
- GET /api/expenses/{id}
- POST /api/expenses
- PUT /api/expenses/{id}
- DELETE /api/expenses/{id}

JWT authentication was enforced through authorization attributes.

Ownership validation was implemented to ensure users can only modify their own expenses.

Data persistence was validated against SQL Server using ADO.NET repositories.

---

---

## Prompt #11 - Unit Testing

Create unit tests for the Expense Tracker application.

Requirements:

* Use xUnit
* Use Moq for dependency mocking
* Use FluentAssertions for assertions
* Test authentication business logic
* Test expense management business logic
* Validate successful scenarios
* Validate error scenarios
* Avoid database dependencies
* Focus on Application layer services

### Validation

The generated unit tests were reviewed manually.

Unit tests were implemented for the Application layer to validate business logic independently from Infrastructure concerns.

Dependencies were mocked using Moq to isolate service behavior and avoid external dependencies such as SQL Server.

Authentication tests were implemented to validate:

* User registration
* Duplicate user detection
* Successful login
* Invalid credentials handling
* Required input validation
* JWT token generation

Expense management tests were implemented to validate:

* Expense creation
* Expense retrieval
* Expense updates
* Expense deletion
* Ownership validation
* Business rule validation
* Invalid input handling

FluentAssertions was used to improve readability and express expected outcomes clearly.

All tests were executed successfully using xUnit.

The test suite validates the core business rules of the application while maintaining complete isolation from persistence and infrastructure components.

### Backend Status

The backend implementation is complete and includes:

* Clean Architecture structure
* SQL Server persistence using ADO.NET
* JWT authentication and authorization
* Expense CRUD operations
* Business rule validation
* Unit testing coverage
* Swagger documentation

The next phase of the assessment consists of implementing the React frontend and integrating it with the existing API.

---

## Prompt #12 - React Frontend Architecture

Design the initial React frontend architecture for the Expense Tracker application.

Requirements:

* React with TypeScript
* Vite
* React Router
* Responsive layout
* Authentication support
* Protected routes
* Service-based API communication
* Separation of concerns
* Maintainable folder structure
* Integration with existing .NET backend

### Validation

The generated frontend architecture was reviewed manually.

A React application was created using Vite and TypeScript.

The project structure was organized to separate:

* Pages
* Components
* Services
* Type definitions

Routing was implemented using React Router.

Protected routes were introduced to restrict access to authenticated areas of the application.

Authentication state was designed to be managed through JWT tokens stored in browser local storage.

A service-based approach was selected for backend communication to maintain separation between UI components and API interaction logic.

The frontend foundation was intentionally kept lightweight to align with the scope of the technical assessment while maintaining scalability and maintainability.

Responsive design considerations were incorporated from the beginning of the implementation process.

The next phase consists of implementing authentication screens and integrating the frontend with the existing backend API.

---

## Prompt #13 - Authentication UI Integration

Create authentication screens for the Expense Tracker React application.

Requirements:

* Login page
* Register page
* React Router navigation
* JWT authentication
* Protected routes
* Integration with existing .NET API
* Responsive layout
* Service-based API communication

### Validation

The generated authentication UI was reviewed manually.

Authentication screens were implemented using React and TypeScript.

Routing was configured using React Router.

Authentication requests were implemented through service abstractions using the browser Fetch API.

JWT tokens returned by the backend were stored in browser local storage.

Protected routes were implemented to prevent unauthenticated access to secured application areas.

The login workflow was successfully validated end-to-end:

* User credentials were submitted from the React application.
* Authentication requests were processed by the .NET backend.
* JWT tokens were returned successfully.
* Tokens were persisted in local storage.
* Authenticated users were redirected to protected pages.

Cross-origin communication between the frontend and backend was configured and validated successfully.

The next phase consists of implementing the expense management user interface.

---

## Prompt #14 - User Interface Refinement

Improve the visual design and user experience of the Expense Tracker application.

Requirements:

* Modern dashboard appearance
* Responsive layout
* Improved visual hierarchy
* Statistics summary cards
* Enhanced navigation experience
* Improved form presentation
* Styled action buttons
* Consistent spacing and typography
* Clear validation feedback
* Professional appearance suitable for production environments

### Validation

The generated user interface improvements were reviewed manually.

The application layout was enhanced to provide a more professional and modern user experience.

A responsive dashboard layout was implemented to support both desktop and mobile devices.

Visual hierarchy was improved through the use of:

* Dashboard header
* Statistics summary cards
* Styled navigation bar
* Consistent card-based design
* Improved spacing and typography

Expense management screens were refined to improve readability and usability.

Action buttons for editing and deleting expenses were redesigned to provide clearer visual distinction and improve user interaction.

Validation feedback areas were introduced to surface backend validation errors in a user-friendly manner.

The final user interface was intentionally kept lightweight while providing a modern and professional appearance appropriate for the scope of the technical assessment.

The visual refinements were validated manually across the authentication and expense management workflows.

## Final Notes

This project was developed using a combination of manual implementation and GenAI-assisted development.

All architecture decisions, generated code, validations, business rules, and user interface refinements were reviewed and validated manually before being incorporated into the solution.

The application includes:

* Clean Architecture
* ASP.NET Core Web API
* SQL Server
* ADO.NET
* JWT Authentication
* Expense CRUD Operations
* Unit Testing
* React Frontend
* Responsive User Interface

The solution was designed to prioritize maintainability, separation of concerns, testability, and a positive user experience while remaining aligned with the scope and timeline of the technical assessment.


# Setup Instructions

## Prerequisites

* .NET 8 SDK
* Node.js 20+
* Docker Desktop

## Clone Repository

```bash
git clone https://github.com/Jorch20/expense-tracker.git

cd ExpenseTracker
```

## Start SQL Server

```bash
cd docker

docker compose up -d
```

Verify container is running:

```bash
docker ps
```

## Create Database

Execute the SQL script located in:

```text
database/ExpenseTracker.sql
```

using SQL Server Management Studio or Azure Data Studio.

## Run Backend

```bash
dotnet restore

dotnet build

dotnet run --project src/ExpenseTracker.Api --launch-profile https

```

Swagger:

```text
Verify the listening URLs displayed in the console output.

Swagger:
https://localhost:<port>/swagger
```

## Run Unit Tests

```bash
dotnet test
```

## Run Frontend

```bash
cd frontend

npm install

npm run dev
```

Frontend:

```text
http://localhost:5173
```

## Continuous Integration

A GitHub Actions workflow automatically executes:

- Restore
- Build
- Unit Tests

for every push and pull request.