# SafeVault – Secure ASP.NET Core Application

## 1. Project Overview

SafeVault is a secure web application developed using ASP.NET Core Razor Pages, .NET 10 and SQL Server.

The project demonstrates secure coding practices, authentication, authorisation and role-based access control (RBAC). It was developed as part of the Security and Authentication project using Microsoft Copilot.

## 2. Technologies Used

- C# and .NET 10
- ASP.NET Core Razor Pages
- SQL Server and LocalDB
- Microsoft.Data.SqlClient
- BCrypt.Net-Next for password hashing
- Cookie-based authentication
- Role-based authorisation
- xUnit for automated testing
- Microsoft Visual Studio and GitHub

## 3. Secure Coding and Input Validation

Server-side validation is implemented using DataAnnotations.

The registration form enforces:

- Username: required, 3–30 characters, ASCII letters, numbers and underscores only.
- Email: required, maximum 254 characters and email format validation.
- Password: required, minimum 12 characters.

`ModelState.IsValid` is checked before database operations and password hashing.

Validation errors are displayed to users without exposing sensitive application information.

## 4. SQL Injection Prevention

Database operations use parameterised SQL queries through `Microsoft.Data.SqlClient`.

User-controlled values are passed as SQL parameters rather than concatenated into SQL statements.

The repository uses explicitly typed parameters for username, email and password hash values.

Database uniqueness constraints enforce unique