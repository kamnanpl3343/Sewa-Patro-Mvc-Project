# SewaPatra

SewaPatra is an **ASP.NET Core MVC web application** built using C#, Razor Views, and a layered project structure.  
The application separates presentation, business logic, and data-access responsibilities to keep the codebase maintainable and easier to extend.

## Technology Stack

- ASP.NET Core MVC
- C#
- Razor Views
- Entity Framework Core or ADO.NET
- SQL Server
- HTML, CSS, JavaScript
- Bootstrap
- Visual Studio

> Update the data-access technology above if the project does not use Entity Framework Core.

## Project Structure

```text
SewaPatra/
├── BusinessLayer/              # Business rules and application logic
├── Controllers/                # MVC controllers handling requests and responses
├── DataAccess/                 # Database access and persistence logic
├── Helpers/                    # Shared helper classes and utility functions
├── Models/                     # Domain models, view models, and data models
├── Properties/                 # Project launch and development settings
├── Views/                      # Razor views displayed to users
├── wwwroot/                    # Static assets such as CSS, JavaScript, and images
├── appsettings.json            # General application configuration
├── appsettings.Development.json# Local development configuration
├── Program.cs                  # Application entry point and service configuration
├── SewaPatra.csproj            # .NET project configuration
└── README.md                   # Project documentation
```

The following generated or machine-specific folders and files should not be committed:

```text
.git/
bin/
obj/
.vs/
*.user
```

## Architecture

The project follows the ASP.NET Core MVC pattern:

- **Model:** Represents application data and business entities.
- **View:** Contains Razor pages used to render the user interface.
- **Controller:** Receives HTTP requests, calls the required business logic, and returns views or redirects.
- **Business Layer:** Contains reusable business rules and coordinates application operations.
- **Data Access Layer:** Handles communication with the database.

Typical request flow:

```text
Browser
   ↓
Controller
   ↓
Business Layer
   ↓
Data Access Layer
   ↓
SQL Server
```

## Prerequisites

Install the following before running the application:

- .NET SDK compatible with the target framework in `SewaPatra.csproj`
- Visual Studio 2022, Visual Studio Code, or JetBrains Rider
- SQL Server or SQL Server Express
- Git

Check your installed .NET version:

```powershell
dotnet --version
```

## Getting Started

### 1. Clone the repository

```powershell
git clone https://github.com/YOUR-USERNAME/YOUR-REPOSITORY.git
cd YOUR-REPOSITORY
```

### 2. Restore dependencies

```powershell
dotnet restore
```

### 3. Configure the database connection

Do not commit a real database username or password to GitHub.

For local development, initialize .NET User Secrets from the folder containing `SewaPatra.csproj`:

```powershell
dotnet user-secrets init
```

Store the connection string:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=YOUR_SERVER;Database=SewaPatra;Trusted_Connection=True;TrustServerCertificate=True;"
```

For SQL Server authentication:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=YOUR_SERVER;Database=SewaPatra;User Id=YOUR_USERNAME;Password=YOUR_PASSWORD;TrustServerCertificate=True;"
```

Keep a non-sensitive placeholder in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": ""
  }
}
```

> Replace `DefaultConnection` with the exact connection-string key used in `Program.cs` or the `DataAccess` layer.

### 4. Create or update the database

If the project uses Entity Framework Core migrations:

```powershell
dotnet ef database update
```

If the project uses SQL scripts or ADO.NET, create the database manually and run the SQL script supplied with the project.

### 5. Build the project

```powershell
dotnet build --configuration Release
```

### 6. Run the application

```powershell
dotnet run
```

Open the URL shown in the terminal, commonly:

```text
https://localhost:5001
```

The actual port may be different and is normally configured in `Properties/launchSettings.json`.

## Configuration

Application settings are loaded from:

```text
appsettings.json
appsettings.Development.json
.NET User Secrets
Environment variables
```

Sensitive values should be stored in User Secrets during development and in secure environment variables or a secret manager in production.

## Git Workflow

Create a branch for each feature or fix:

```powershell
git checkout -b feature/feature-name
```

Commit changes with a clear message:

```powershell
git add .
git commit -m "feat: add feature description"
git push -u origin feature/feature-name
```

Recommended commit prefixes:

```text
feat:     new functionality
fix:      bug fix
refactor: internal code improvement
docs:     documentation update
test:     test-related change
chore:    tooling or configuration change
```

## Security

Before publishing the repository, confirm that it does not contain:

- SQL Server passwords
- API keys
- JWT keys
- Email credentials
- Production connection strings
- Personal or customer data
- Database backup files
- `.env` or local configuration files

Recommended `.gitignore` entries:

```gitignore
.vs/
bin/
obj/
*.user
*.suo
.env
.env.*
appsettings.Local.json
*.mdf
*.ldf
*.bak
*.db
```

## Future Improvements

Possible improvements for this project include:

- Unit and integration tests
- Structured logging
- Centralized exception handling
- Input validation
- Role-based authorization
- CI/CD with GitHub Actions
- Deployment documentation

## License

This project is intended for educational and portfolio purposes unless a separate license is provided.
