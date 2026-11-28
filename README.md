# DMS – Document Management System

### Organize, Manage, and Access Documents Efficiently

DMS (Document Management System) is a web-based application developed using ASP.NET Core MVC to provide a structured approach to document storage and organization.

The application aims to simplify document management by allowing users to organize documents into categories, maintain document metadata, and manage their personal document collections through a centralized platform.

Built using ASP.NET Core MVC, Entity Framework Core, and SQL Server, the project demonstrates modern web application architecture, relational database management, and user-specific data handling.

> **Project Status:** Under Development

## Core Functionalities

### 1. User Management
- User account management using ASP.NET Core Identity.
- User-specific document ownership.
- Authentication and authorization integration.

### 2. Document Management
- Store document metadata.
- Maintain document names, file paths, types, and sizes.
- Associate documents with their respective owners.
- Track document upload dates and descriptions.

### 3. Category Management
- Organize documents into meaningful categories.
- Associate documents with specific categories.
- Maintain user-specific category records.
- Prevent duplicate category names for the same user.

### 4. Database Management
- Relational database integration using SQL Server.
- Entity relationships managed through Entity Framework Core.
- Database schema management using Code First Migrations.
- Structured data handling with entity relationships and constraints.

## Technology Stack

| Technology | Purpose |
|---|---|
| C# | Backend programming |
| .NET 10 | Application platform |
| ASP.NET Core MVC | Web application framework |
| Entity Framework Core 10 | ORM and database operations |
| SQL Server | Relational database |
| ASP.NET Core Identity | User authentication |
| Razor Views | Dynamic user interface |
| HTML, CSS, Bootstrap | Frontend development |

## Application Architecture

The application follows the Model-View-Controller (MVC) architectural pattern.

- **Models:** Define application entities such as ApplicationUser, Category, and Document.
- **Views:** Provide the user interface using Razor syntax.
- **Controllers:** Handle incoming requests and coordinate application operations.
- **Entity Framework Core:** Manages database communication and relationships.
- **ASP.NET Core Identity:** Provides the foundation for user authentication and account management.

## Database Design

The primary entities include:

- **ApplicationUser:** Represents registered users.
- **Category:** Stores document category information and ownership.
- **Document:** Maintains document metadata, including file information, descriptions, ownership, and category associations.

The database design incorporates relational constraints and indexing to support structured data management.

## Getting Started

### Prerequisites

- .NET 10 SDK
- Visual Studio 2022 or compatible IDE
- SQL Server
- SQL Server Management Studio (optional)

### Installation

1. Clone the repository:

   ```bash
   git clone https://github.com/Alwinantony-2004/DMS.git
   ```

2. Navigate to the project directory:

   ```bash
   cd DMS
   ```

3. Restore dependencies:

   ```bash
   dotnet restore
   ```

4. Configure your SQL Server connection string in `appsettings.json`.

5. Apply database migrations (once the application project and migrations are available):

   ```bash
   dotnet ef database update
   ```

6. Run the application:

   ```bash
   dotnet run
   ```

## Project Objectives

- Develop a structured document management platform.
- Implement user-specific data management.
- Understand MVC architecture and dependency injection.
- Integrate Entity Framework Core with SQL Server.
- Apply database relationships, constraints, and migrations.
- Explore authentication and authorization using ASP.NET Core Identity.

## Future Enhancements

- Document upload and download functionality.
- Advanced document search and filtering.
- Document preview.
- Role-based access control.
- Document version tracking.
- Improved dashboard and document analytics.

## Developer

**Alwin Antony**

[GitHub Profile](https://github.com/Alwinantony-2004)

---

*DMS – Simplifying Document Organization and Management.*
