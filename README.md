# Atos Eviden Flags

## Table of Contents

-  [About](#about)

-  [Features](#features)

-  [Technologies Used](#technologies-used)

-  [Getting Started](#getting-started)

   -  [Prerequisites](#prerequisites)

   -  [Installation](#installation)

   -  [Running the App](#running-the-app)

-  [Project Structure](#project-structure)

-  [Dependencies](#dependencies)

-  [Security Considerations](#security-considerations)

-  [Build & Deployment Notes](#build--deployment-notes)

-  [Contact](#contact)

## File Structure

```plaintext
AtosEvidenFlags.sln
|
├── AtosEvidenFlags.Presentation/
│ ├── AtosEvidenFlags.Presentation.csproj
│ ├── Controllers/
│ │ ├── KlantenController.cs
│ │ ├── AccountController.cs
│ │ ├── SearchController.cs
│ ├── Models/
│ │ ├── SearchInvoiceViewModel.cs
│ │ └── KlantenViewModels/
│ │ └── FlagMastOffersViewModel.cs
│ │ └── FactuurViewModel.cs
│ │ └── FlagMastOrdersViewModel.cs
│ │ └── HerinneringViewModel.cs
│ │ └── HuurcontractViewModel.cs
│ │ └── KlanetenViewModel.cs
│ │ └── PrintedOffersViewModel.cs
│ │ └── PrintedOrdersViewModel.cs
│ ├── Views/
│ │ └── Klanten/
│ │ ├── CreateInvoice.cshtml
│ │ ├── \_InsideLinesTable.cshtml
│ │ ├── CreateFlagMastOffer.cshtml
│ │ ├── CreateFlagMastOrder.cshtml
│ │ ├── CreatePrintedFlagOffer.cshtml
│ │ ├── CreatePrintedFlagOrder.cshtml
│ │ ├── Klanten.cshtml
│ │ ├── RentingContract.cshtml
│ │ ├── CreateReminder.cshtml
│ │ └── Home/
│ │ ├── Index.cshtml
│ │ ├── Privacy.cshtml
│ │ └── Account/
│ │ ├── Login.cshtml
│ │ └── Search/
│ │ ├── SearchInvoice.cshtml
│ │ ├── SearchOrder.cshtml
│ │ └── Shared/
│ │ ├── \_AccountLayout.cshtml
│ │ ├── \_KlantenLayout.cshtml
│ │ ├── \_SearchLayout.cshtml
│ │ ├── \_ValidationScriptsPartial.cshtml
│ │ ├── Error.cshtml
│ └── wwwroot/
│ └── Program.cs/
│
├── AtosEvidenFlags.BLL/
│ ├── AtosEvidenFlags.BLL.csproj
│ ├── DTO/
│ │ ├── ArtikelDTO.cs
│ │ ├── ArtikelsubgroepDTO.cs
│ │ ├── BetalingsvormDTO.cs
│ │ ├── DruktypeDTO.cs
│ │ ├── FactuurDTO.cs
│ │ ├── FactuurRegelsDTO.cs
│ │ ├── FactuurTextDTO.cs
│ │ ├── HerinneringDTO.cs
│ │ ├── HerinneringFactuurDTO.cs
│ │ ├── HuurcontractDTO.cs
│ │ ├── HuurcontractRegelsDTO.cs
│ │ ├── KiezenDTO.cs
│ │ ├── KiezenIIDTO.cs
│ │ ├── KlantDTO.cs
│ │ ├── LeverancierDTO.cs
│ │ ├── LeveringDTO.cs
│ │ ├── MyCompanyInformationDTO.cs
│ │ ├── OrderBedrukteVlaggenDTO.cs
│ │ ├── OrderBedrukteVlaggenRegelsDTO.cs
│ │ ├── OrderBetalingDTO.cs
│ │ ├── OrderVlaggenEnMastenDTO.cs
│ │ ├── OrderVlaggenEnMastenRegelsDTO.cs
│ │ ├── PrijsopgaveBedrukteVlaggenDTO.cs
│ │ ├── PrijsopgaveBedrukteVlaggenRegelsDTO.cs
│ │ ├── PrijsopgaveVlaggenEnMastenDTO.cs
│ │ ├── PrijsopgaveVlaggenEnMastenRegelsDTO.cs
│ │ ├── VlagformaatDTO.cs
│ │ ├── WerknemersDTO.cs
│ ├── Interfaces/
│ │ ├── IAuthenticationService.cs
│ │ ├── IEmployeeService.cs
│ │ ├── IFactuurService.cs
│ │ ├── ILeverancierService.cs
│ │ ├── IOfferteVlagMastService.cs
│ │ ├── IOrderFlagMastService.cs
│ │ ├── IOrderVlaggenMastService.cs
│ │ ├── IPDFService.cs
│ │ ├── IPrijsopgaveBedrukteVlaggenRegelsService.cs
│ │ ├── IPrijsopgaveBedrukteVlaggenService.cs
│ │ └── TestingInterfaces/
│ │ └── IAuthManager.cs
│ │ └── IClientManager.cs
│ │ └── IEmployeeManager.cs
│ │ └── IFactuurManager.cs
│ │ └── IOrderFlagMastManager.cs
│ ├── Services/
│ │ ├── AuthenticationService.cs
│ │ ├── EmailService.cs
│ │ ├── EmployeeService.cs
│ │ ├── FactuurService.cs
│ │ ├── HerrineringService.cs
│ │ ├── KlantenService.cs
│ │ ├── LeverancierService.cs
│ │ ├── OfferteVlagMastService.cs
│ │ ├── OrderBedrukteVlaggenRegelsService.cs
│ │ ├── OrderBedrukteVlaggenService.cs
│ │ ├── OrderFlagMastService.cs
│ │ ├── OrderVlaggenMastService.cs
│ │ ├── PDFService.cs
│ │ ├── PrijsopgaveBedrukteVlaggenRegelsService.cs
│ │ ├── PrijsopgaveBedrukteVlaggenService.cs
│ └── Settings/
│ │ ├── EmailSettings.cs
│  
├── AtosEvidenFlags.DAL/
│ ├── AtosEvidenFlags.DAL.csproj
│ ├── Interfaces/
│ │ ├── IEmployeeRepo.cs
│ │ ├── IFactuurRepo.cs
│ │ ├── ILeverancierRepo.cs
│ │ ├── IPrijsopgaveBedrukteVlaggenRegelsRepo.cs
│ │ ├── IPrijsopgaveBedrukteVlaggenRepo.cs
│ │ ├── IOrderFlagMastRepo.cs
│ │ ├── IOrderVlaggenMastRepo.cs
│ │ ├── IPrijsopgaveBedrukteVlaggenRegelsRepo.cs
│ │ ├── IPrijsopgaveBedrukteVlaggenRepo.cs
│ │ ├── IPrijsopgaveVlaggenEnMastenRepo.cs
│ │
│ ├── Models/
│ │ ├── Artikel.cs
│ │ ├── Artikelsubgroep.cs
│ │ ├── Betalingsvorm.cs
│ │ ├── Druktype.cs
│ │ ├── Factuur.cs
│ │ ├── FactuurRegels.cs
│ │ ├── FactuurText.cs
│ │ ├── Herinnering.cs
│ │ ├── HerinneringFactuur.cs
│ │ ├── Huurcontract.cs
│ │ ├── HuurcontractRegels.cs
│ │ ├── Kiezen.cs
│ │ ├── KiezenII.cs
│ │ ├── Klant.cs
│ │ ├── Leverancier.cs
│ │ ├── Levering.cs
│ │ ├── MyCompanyInformation.cs
│ │ ├── OrderBedrukteVlaggen.cs
│ │ ├── OrderBedrukteVlaggenRegels.cs
│ │ ├── OrderBetaling.cs
│ │ ├── OrderVlaggenEnMasten.cs
│ │ ├── OrderVlaggenEnMastenRegels.cs
│ │ ├── PrijsopgaveBedrukteVlaggen.cs
│ │ ├── PrijsopgaveBedrukteVlaggenRegels.cs
│ │ ├── PrijsopgaveVlaggenEnMasten.cs
│ │ ├── PrijsopgaveVlaggenEnMastenRegels.cs
│ │ ├── Vlagformaat.cs
│ │ ├── Werknemers.cs
│ │
│ ├── Repositories/
│ │ ├── FactuurRepo.cs
│ │ ├── HerrineringRepo.cs
│ │ ├── OrderBedrukteVlaggenRegelsRepo.cs
│ │ ├── OrderVlaggenMastRepo.cs
│ │ ├── PrijsopgaveBedrukteVlaggenRepo.cs
│ │ ├── PrijsopgaveVlaggenEnMastenRepo.cs
│ │ ├── OrderBetalingRepo.cs
│ │ ├── LeverancierRepo.cs
│ │ ├── KlantenRepo.cs
│ │ ├── EmployeeRepository.cs
│ │ ├── EmployeeRepo.cs
│ │ ├── ArtikelRepository.cs
│ │
│ ├── ApplicationDbContext.cs
│ ├── ApplicationDbContextFactory.cs
│
├── AtosEvidenFlags.MSTests/
│ ├── AtosEvidenFlags.MSTests.csproj
│ ├── MSTestSettings.cs
│ ├── ClientServiceTest.cs
│ ├── FactuurServiceTest.cs
│ ├── Managers/
│ │ ├── FactuurManager.cs
│ │ └── OrderFlagMastManager.cs
│ └── OrderFlagMastServiceTest.cs
│
├── MigrationTool/
│ ├── MigrationTool.csproj
│ ├── Program.cs
│ └── CsvMaps/

## About

> The client currently operates a legacy application built with Microsoft Access, used for registering sales and generating customer invoices. The system includes multiple role-based views for managing customer details, order entries, and invoice dispatching. Currently, invoices are sent via Microsoft Outlook.
> The existing application is built on outdated and unsupported technologies, limiting scalability, maintainability, and performance. These limitations also pose risks for future upgrades and expansion.

> The goal of this project is to **rebuild the application from the ground up using modern technologies** while preserving its existing functionality and workflow. The transition aims to be seamless for end users, avoiding the need for retraining. The new user interface will remain simple and familiar, prioritizing intuitiveness and user-friendliness.

## Features

> This application allows users to manage clients, orders, quotations, rental contracts, and invoices through a clean and user-friendly interface. It includes a secure login system with role-based access, where administrators can also manage user accounts. The system automatically sends documents like invoices and contracts via email.

> Users can import and export data in different file formats, and view detailed reports based on the information stored in the MySQL database. The app is built with a 3-layer architecture and is fully documented. It’s designed in Dutch and features a responsive interface that works across devices. A dashboard provides key insights such as recent sales, pending invoices, and user activity.

---

## Technologies Used

-  **ASP.NET Core with Razor Pages** – Web framework for building the application.
-  **Entity Framework Core** – An object-relational mapper (ORM) that simplifies database access and management.
-  **Pomelo.EntityFrameworkCore.MySql** – EF Core provider to enable communication with a MySQL database.
-  **Microsoft.AspNetCore.Identity** – Manages user authentication, roles, and security.
-  **MySQL** – The relational database system used for data storage.
-  **HTML**&**CSS** – For frontend design and responsive UI.

## Getting Started

### Prerequisites

Before you begin, make sure you have the following installed and set up:

-  [.NET SDK (version 9.0+)](https://dotnet.microsoft.com/download)
-  MySQL Server installed and running
-  Access to the project repository on GitLab

## Installation

1. Clone the repository from GitLab:

   ```bash
   git clone https://git.fhict.nl/I558150/atos-eviden-flags.git
   ```

2. Navigate to the project directory:

   ```bash
   cd atos-eviden-flags
   ```

3. Restore NuGet Packages:

   ```bash
   dotnet restore
   ```

4. Build the project:
   ```bash
   dotnet build
   ```

After building the project, you will need to set up and migrate the database to ensure the application runs properly. This is done using the migration tool provided with the project.

For detailed instructions on how to use the migration tool, please refer to the [Migration Tool Guide](MigrationToolGuide.md).

### Running the App

```bash
dotnet run
```

Make sure your MySQL server is running and your database has been migrated using the migration tool before starting the app.

## Project Structure

This application follows a **3-layered architecture**, a common design pattern in enterprise software development. It separates the application into distinct, independent layers:

-  ### 1. Presentation Layer (`AtosEvidenFlags.Presentation`)

Responsible for the UI and user interactions. Built using ASP.NET Core Razor Pages, this layer manages HTTP requests, views, and user input. It communicates only with the Business Logic Layer (BLL), never directly with the database.

-  ### 2. Business Logic Layer (BLL) (`AtosEvidenFlags.BLL`)

Contains the core application logic, rules, and services. This layer processes user input from the presentation layer, enforces business rules, and manages interactions between the UI and data. It ensures that the system behaves consistently across all workflows.

-  ### 3. Data Access Layer (DAL) (`AtosEvidenFlags.DAL`)

Handles all interactions with the database using Entity Framework Core. It defines the `DbContext`, entity models, and repository methods. This layer is responsible for querying and persisting data but does not include business logic or UI-related code.

---

The layered approach enhances **maintainability, scalability, and testability** by clearly separating responsibilities:

-  **Separation of concerns**  
   Each layer is responsible for a specific role, reducing complexity and making the codebase easier to manage.

-  **Improved testability**  
   The business logic can be tested independently of UI and database concerns.

-  **Better scalability**  
   Features or technologies in one layer can be upgraded without major changes to others.

-  **Reusability**  
   Code in the BLL and DAL can be reused by different frontends (e.g., web, API, mobile).

This structure encourages clean, modular code, aligns with SOLID principles, and makes the application easier to maintain, extend, and work on as a team.

## Dependencies

> Since this project follows a layered architecture, each layer uses a defined set of NuGet packages to fulfill its responsibilities. These dependencies are critical for tasks such as database access, identity management, email services, or PDF generation.
>
> For a complete breakdown of the dependencies by layer—including explanations of their roles and usage—please refer to the dedicated documentation: [Dependencies](Dependencies.md)

## Security Considerations

This project incorporates several security features to protect user data and ensure secure access:

-  **Authentication and Authorization**  
   The application leverages **ASP.NET Core Identity** to manage user authentication and role-based authorization. Only authorized users can access restricted areas, such as administrative functions.

-  **Password Security**  
   User passwords are securely hashed and salted using the built-in Identity mechanisms before storage, preventing plain-text password exposure.

-  **Role-Based Access Control (RBAC)**  
   Access to sensitive features and data is limited by roles. For example, only users with the "Administrator" role can manage user accounts and system settings.

-  **Data Validation and Sanitization**  
   All user inputs are validated and sanitized to prevent common vulnerabilities such as SQL injection and cross-site scripting (XSS).

-  **Secure Communication**  
   It is recommended to deploy the application over HTTPS to ensure encrypted data transmission between client and server.

-  **Error Handling and Logging**  
   Sensitive information is not exposed in error messages. Logs capture security-relevant events without revealing confidential data.

By following these security practices, the application maintains a secure environment for users and data integrity.

## Build & Deployment Notes

> -  **Application requirements:** Runs on **.NET 9.0** and requires **MySQL 8.0+**.
> -  **Recommended environment:** Deploy on Windows Server with **IIS** and **MySQL Workbench** installed.
> -  **Important:** Update configuration files (e.g., `appsettings.json`) with production credentials before deployment.

---

## Contact

For any questions, suggestions, or issues related to this project, feel free to reach out to the development team:

-  **Stefano Schiavone**

Phone number: +39 331 608 8174  
Email address: [558150@student.fontys.nl](mailto:558150@student.fontys.nl)

-  **Ivan Milokhodov**

Phone number: +380 97 994 72 92  
Email address: [558992@student.fontys.nl](mailto:558992@student.fontys.nl)

-  **Ivan Dalemski**

Phone number: +359 88 287 2361  
Email address: [546396@student.fontys.nl](mailto:546396@student.fontys.nl)

-  **Aleyna Hasanova**

Phone number: +359 89 591 8580  
Email address: [549101@student.fontys.nl](mailto:549101@student.fontys.nl)

-  **Giuseppe Evangelista**

Phone number: +31 6 24486547  
Email address: [550466@student.fontys.nl](mailto:550466@student.fontys.nl)

-  **Dávid Dulovič**

Phone number: +421 902 672 879  
Email address: [555679@student.fontys.nl](mailto:555679@student.fontys.nl)
