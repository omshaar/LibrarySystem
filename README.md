# Library System

A simple ASP.NET Core MVC application to manage a library: books, users, and borrowings. Uses Dapper with SQL Server (LocalDB or SQL Express), AutoMapper for DTO mapping, and Bootstrap for UI.

## Features
- **Books**
  - List, search, create, edit, delete
  - Borrow availability tracking (`AvailableCopies`, `TotalCopies`)
- **Users**
  - List, create, edit, delete, view details
- **Borrowings**
  - Borrow a book to a user
  - List all borrowings with status (Borrowed/Returned)
  - Return book workflow and overdue highlighting
- **Error handling**
  - Centralized exception handling middleware and user-friendly TempData messages
- **Mapping**
  - AutoMapper profile in `LibrarySystem.Business/Mappings/AutoMapperProfile.cs`

## Tech Stack
- **Backend**: ASP.NET Core 8 MVC
- **Data**: Dapper + Microsoft.Data.SqlClient
- **Mapping**: AutoMapper
- **UI**: Razor Views, Bootstrap 5 (CDN)

## Project Structure
- `LibrarySystem.Web/` - Web (MVC) project
- `LibrarySystem.Business/` - Services, DTOs, mappings, DI
- `LibrarySystem.Data/` - Dapper repositories, connection factory, models

Key files:
- `LibrarySystem.Web/Program.cs` – middleware and route setup
- `LibrarySystem.Data/DbConnectionFactory.cs` – builds SQL connections from config
- `LibrarySystem.Business/Extensions/ServiceCollectionExtensions.cs` – DI wiring (repos, services, AutoMapper)
- `LibrarySystem.Business/Mappings/AutoMapperProfile.cs` – maps between Models and DTOs

## Prerequisites
- .NET 8 SDK
- SQL Server (choose one):
  - LocalDB (recommended for dev): `(localdb)\MSSQLLocalDB`
  - SQL Server Express: `.\SQLEXPRESS`

## Installation
1. Clone/open the project folder.
2. Restore dependencies:
   ```bash
   dotnet restore
   ```
3. Ensure required NuGet packages exist (already included in csproj files):
   - Business: `AutoMapper`, `AutoMapper.Extensions.Microsoft.DependencyInjection`
   - Data: `Dapper`, `Microsoft.Data.SqlClient`
   - Web: `Microsoft.AspNetCore.Mvc.Razor.RuntimeCompilation` (optional for dev)

## Database Setup
You can use LocalDB (easiest) or SQL Express.

- LocalDB (recommended):
  ```bash
  sqllocaldb start MSSQLLocalDB
  sqlcmd -S "(localdb)\\MSSQLLocalDB" -i "Database/LibrarySystemDB.sql"
  ```
  Set the connection string in `LibrarySystem.Web/appsettings.json`:
  ```json
  {
    "ConnectionStrings": {
      "LibrarySystemDB": "Server=(localdb)\\MSSQLLocalDB;Database=LibrarySystemDB;Trusted_Connection=True;MultipleActiveResultSets=true"
    }
  }
  ```

- SQL Express:
  ```bash
  sqlcmd -S ".\\SQLEXPRESS" -i "Database/LibrarySystemDB.sql"
  ```
  Connection string:
  ```json
  {
    "ConnectionStrings": {
      "LibrarySystemDB": "Server=.\\SQLEXPRESS;Database=LibrarySystemDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
    }
  }
  ```

The schema + seed script is at `Database/LibrarySystemDB.sql`.

## Running the App
From the repository root:
```bash
dotnet run --project "LibrarySystem.Web/LibrarySystem.Web.csproj"
```
Then open the URL shown in the console, for example:
- http://localhost:5170 (http)
- https://localhost:7170 (https)

If you see HTTPS warnings locally, you can trust the dev cert:
```bash
dotnet dev-certs https --trust
```

## Styling & Scripts
The layout uses Bootstrap and jQuery via CDN in `LibrarySystem.Web/Views/Shared/_Layout.cshtml`.
- Ensure `wwwroot/css/site.css` and `wwwroot/js/site.js` exist to avoid 404s.
- Alternatively, install client libraries locally using LibMan:
  ```bash
  dotnet tool install -g Microsoft.Web.LibraryManager.Cli
  libman init
  libman install bootstrap@5.3.3 -d wwwroot/lib/bootstrap
  libman install jquery@3.7.1 -d wwwroot/lib/jquery
  ```

## Screenshots
- Home page
  - `![Home](docs/screenshots/home.png)`
- Books list
  - `![Books](docs/screenshots/books.png)`
- Users list
  - `![Users](docs/screenshots/users.png)`
- Borrowings
  - `![Borrowings](docs/screenshots/borrowings.png)`
- Borrow/Return flows
  - `![Borrow](docs/screenshots/borrow.png)`
  - `![Return](docs/screenshots/return.png)`

## License
This project is for evaluation purposes.
