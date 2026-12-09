# SSD_LAB1 – Software Development Group Project

## Project Overview

SSD_LAB1 is an ASP.NET Core MVC web application developed as part of the Secure Software Development course at Mohawk College.

The application provides a company management system where users with different roles can manage company information, contacts, contracts, and messages.

## Repository and Live Website

- **Live Azure Website:** https://ssd-grouplab-bsajcja7exddewbs.swedencentral-01.azurewebsites.net/
- **GitHub Repository:** https://github.com/DessySN/SSD-Assignment-Group12

## Technologies Used

- C#
- ASP.NET Core MVC
- .NET 10
- Entity Framework Core
- Microsoft SQL Server
- ASP.NET Core Identity
- HTML, CSS and JavaScript
- Microsoft Azure App Service

## User Roles

The application uses role-based authorization with two main roles:

**Supervisor**
- Manage companies.
- Manage company contacts.
- Manage company contracts.
- Access administrative functions.

**Employee**
- View company information.
- View company contacts and contracts.
- Access authorized application features.
- Use the Message Board.

## Main Features

- User registration and authentication.
- Role-based access control.
- Company management.
- Company contact management.
- Company contract management.
- Message Board functionality.
- Input validation and data protection.
- Account lockout after repeated failed login attempts.

## Requirements

To run the project locally, you will need:

- Visual Studio 2026 or a compatible version of Visual Studio.
- .NET 10 SDK.
- SQL Server LocalDB.
- Git.

## Installation and Setup

### 1. Clone the Repository

Clone the repository using Git:

```bash
git clone https://github.com/DessySN/SSD-Assignment-Group12.git
```

Open the downloaded repository folder.

### 2. Open the Solution

Open `SSD_LAB1.slnx` using Visual Studio.

Set `SSD_LAB1` as the startup project.

### 3. Configure User Secrets

The application requires a seeded-user password to create the default Supervisor and Employee accounts.

The password is stored using ASP.NET Core User Secrets instead of being hardcoded in the source code.

Open the Visual Studio terminal and navigate to the folder containing `SSD_LAB1.csproj`.

Run:

```bash
dotnet user-secrets set "SeedUsers:Password" "YourStrongPasswordHere"
```

Replace `YourStrongPasswordHere` with a strong password of your choice.

**Important:** Do not commit actual passwords or other sensitive credentials to GitHub.

### 4. Configure the Database

The application uses SQL Server LocalDB for local development.

Ensure that your database connection string is configured correctly in your local application configuration or User Secrets.

### 5. Apply Database Migrations

Open the Visual Studio Package Manager Console.

Select the `SSD_LAB1` project and run:

```powershell
Update-Database
```

This applies the existing Entity Framework Core migrations to your local database.

### 6. Run the Application

In Visual Studio:

1. Build the solution.
2. Set `SSD_LAB1` as the startup project.
3. Press **F5** or select **Start**.
4. The application should open in your browser.

## Seeded User Accounts

The application creates default Supervisor and Employee accounts when they do not already exist.

The account email addresses are:

| Role | Email |
|---|---|
| Supervisor | supervisor@mohawkcollege.ca |
| Employee | employee@mohawkcollege.ca |

The password for these accounts is configured through the `SeedUsers:Password` User Secrets setting.

## Security Features

The application includes:

- ASP.NET Core Identity password hashing.
- Role-based authorization.
- Anti-forgery token validation.
- Model validation and input length restrictions.
- Account lockout after repeated failed login attempts.
- HTTPS redirection.
- Secure authentication cookie configuration.
- Protection against common overposting issues.

## Deployment

The application is hosted using Microsoft Azure App Service.

Live application:

https://ssd-grouplab-bsajcja7exddewbs.swedencentral-01.azurewebsites.net/

## Group Information

**Project:** SSD_LAB1  
**Course:** Secure Software Development – COMP-10203  
**College:** Mohawk College  
**Group:** 12

**Source Code:**  
https://github.com/DessySN/SSD-Assignment-Group12
