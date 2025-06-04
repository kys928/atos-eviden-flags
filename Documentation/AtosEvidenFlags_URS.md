
# User Requirements Specification (URS)

**Project Name:** Atos Eviden Flags  
**Date:** June 2025  

---

## 1. Purpose
The purpose of this document is to define the user requirements for the *Atos Eviden Flags* system. The system replaces a legacy Microsoft Access-based solution used for managing customer data, sales, quotations, rental contracts, and invoice generation. This rebuild uses modern, supported technologies (e.g., .NET Core, MySQL, Razor Pages) to improve scalability, maintainability, and performance, while preserving the current workflows to ensure a seamless user transition with no retraining required.


---

## 2. Scope

This application will:
- Replace the legacy Access-based system.
- Maintain the same workflows and interface familiarity to avoid retraining.
- Allow users to manage customers, sales, invoices, contracts, and quotations.
- Include secure login, role-based access, email dispatching, and reporting.
- Support responsive web usage on multiple devices.
- Automatic dispatch of documents (e.g., invoices, contracts) via email.

This project does **not** include:
- Mobile-native applications (although it is responsive on mobile).
- Integration with external accounting or ERP systems.


---

## 3. Overview

Atos Eviden Flags is a role-based web application for internal business use. It handles customer registration, sales tracking, rental contracts, quotations, invoicing, and data reporting. The system runs on ASP.NET Core with Razor Pages, using a layered architecture to separate responsibilities and enhance maintainability.

---

## 4. User Needs & Expectations

- Intuitive interface with minimal learning curve.
- Secure and reliable system with role-based permissions.
- Ability to import/export data.
- Email dispatching of documents.
- Dashboard with real-time overviews.
- Dutch language support.
- Responsive design for use on desktops, tablets, and phones.
- Role-based access to ensure appropriate control.


---

## 5. Functional Requirements

| ID | Requirement Description |
|----|--------------------------|
| FR-01 | The system shall support secure login and logout using ASP.NET Identity. |
| FR-02 | The system shall allow users to create, update, and delete customer records. |
| FR-03 | The system shall allow users to register and manage sales, quotations, and rental contracts. |
| FR-04 | The system shall be able to send invoices and contracts via email. |
| FR-05 | The system shall use a MySQL database for persistent data storage. |

---

## 6. Non-Functional Requirements

| ID | Requirement Description |
|----|--------------------------|
| NFR-01 | The system shall be available 99.5% of the time during business hours. |
| NFR-02 | The system shall respond to standard user requests within 3 seconds. |
| NFR-03 | The application shall be designed responsively for all screen sizes. |
| NFR-04 | The system shall use HTTPS for secure communication. |
| NFR-05 | The UI shall be provided in Dutch. |

---

## 7. User Roles

| Role | Permissions |
|------|-------------|
| Staff | Manage clients, contracts, quotations, and generate/send invoices. |
| Admin | Full access: staff permissions + editing of exisitng records. |

---

## 8. User Interface Requirements

- Clean and user-friendly layout using Razor Pages.
- UI components should be responsive, with proper contrast and legibility.
- Navigation menu for major modules (Clients, Contracts, Invoices, etc.).
- Forms for entering and editing data.
- Forms must validate input both on client and server sides.
- Export and print options for reports.
- The UI should try to replicate existing legacy ui as closely as possible.

---

## 9. Regulatory & Compliance Requirements

- All stored passwords must be hashed and salted.
- The application must sanitize inputs to prevent XSS and SQL injection.


---

## 10. Assumptions and Constraints

- The system will run on .NET 9.0 and MySQL 8.0+.
- Deployment is on a Windows or Linux Server.
- Admins are responsible for configuration files and credentials (e.g., `appsettings.json`).