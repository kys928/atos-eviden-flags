# Dependencies

### Below is a breakdown of the dependencies used in each layer.


## **Presentation Layer**

### Main Packages

| Package                         | Purpose                                                                 |
|---------------------------------|-------------------------------------------------------------------------|
| `Microsoft.AspNetCore.Identity` | Provides authentication and authorization (login, roles, secure access). |
| `Microsoft.EntityFrameworkCore`| ORM for interacting with the database using .NET objects.               |
| `Pomelo.EntityFrameworkCore.MySql` | Enables EF Core to connect to MySQL databases.                     |

### Configuration Files

- **`appsettings.json`**  
  Base configuration settings including logging and placeholder connection strings.

- **`appsettings.Development.json`**  
  Development-specific overrides, such as actual MySQL connection values.

- **`launchSettings.json`**  
  Development launch settings:
  - Environment: `Development`  
  - URL bindings: `http://localhost:5179`  
  - Profiles for Visual Studio or `dotnet run`

---

## **Business Logic Layer**

### Main Packages

| Package               | Purpose                                                                 |
|-----------------------|-------------------------------------------------------------------------|
| `MailKit`             | For sending/receiving emails using SMTP.                   |
| `Microsoft.AspNetCore.Identity` | Identity services reused here for role-based logic.            |
| `Newtonsoft.Json`     | JSON serialization and deserialization.                                |
| `PdfSharpCore`        | Generate PDF files (e.g., reports, invoices).                           |

---

## **Data Access Layer**

### Main Packages

| Package                                | Purpose                                                                 |
|----------------------------------------|-------------------------------------------------------------------------|
| `Microsoft.AspNetCore.Identity`        | Identity support in data models.                                       |
| `Microsoft.EntityFrameworkCore`        | Core ORM functionality.                                                |
| `Microsoft.EntityFrameworkCore.Design` | Development tools for EF Core (e.g., migrations).                      |
| `Microsoft.EntityFrameworkCore.Relational` | Provides relational DB-specific EF features.                     |
| `Microsoft.EntityFrameworkCore.SqlServer` | Enables EF Core to use SQL Server.                               |
| `Pomelo.EntityFrameworkCore.MySql`     | Enables EF Core to use MySQL.                                          |

---

<br><br>

### ***Runtime Dependencies***

These packages are required for the app to function at runtime in both development and production environments:

- `Microsoft.AspNetCore.Identity`



- `Microsoft.EntityFrameworkCore`


- `Pomelo.EntityFrameworkCore.MySql`


- `Microsoft.EntityFrameworkCore.Relational`


- `Microsoft.EntityFrameworkCore.SqlServer`


- `MailKit`


- `Newtonsoft.Json`


- `PdfSharpCore`


### ***Development-only Dependencies***

These packages and files are only needed during development (e.g., for local testing, debugging, or running migrations):

- `Microsoft.EntityFrameworkCore.Design`


- `Microsoft.EntityFrameworkCore.Tools`


- `appsettings.Development.json`, `launchSettings.json`



<br><br>
<br><br>
<br><br>
<br><br>
<br><br>
[⬅ Back to README](README.md)
