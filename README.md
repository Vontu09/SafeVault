# SafeVault – Secure ASP.NET Core Application

## 1. Project Overview

SafeVault is a secure web application developed using ASP.NET Core Razor Pages, .NET 10 and SQL Server.

The project demonstrates secure coding practices, input validation, authentication, authorisation and role-based access control (RBAC). It was developed as part of the Security and Authentication project using Microsoft Copilot.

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

Database uniqueness constraints enforce unique usernames and email addresses. Duplicate-key handling also protects against registration conflicts caused by simultaneous requests.

A manual SQL injection login attempt was performed using a typical SQL injection payload. The application returned a generic invalid-credentials response.

**Testing limitation:** SQL injection prevention was reviewed through the repository implementation and manual testing. A dedicated automated SQL injection penetration test is not included in the 21-test suite.

## 5. Password Security and Authentication

Passwords are hashed using BCrypt.Net-Next before being stored in the database.

The application does not store plain-text passwords.

During login, the submitted password is verified against the stored BCrypt hash.

Authentication uses ASP.NET Core cookie authentication.

The application includes:

- Login and registration pages.
- Secure password verification.
- Authentication cookies.
- Configured cookie expiry and sliding expiration.
- Logout functionality that signs out the user.
- Generic login error messages to avoid revealing whether an account exists.

## 6. Role-Based Authorisation (RBAC)

The application supports role-based access control using a role stored against each user account.

Two roles are supported:

- **User:** Can access authenticated user pages.
- **Admin:** Can access the administrative dashboard.

The Admin page is protected using the ASP.NET Core Authorize attribute with the Admin role requirement.

The Welcome page requires authentication.

Access-denied handling is implemented for users who do not have the required permissions.

The navigation menu displays links according to authentication status and role. Hiding a navigation link is not treated as a security control; access is enforced on the server.

## 7. Cross-Site Scripting (XSS) Prevention

The application uses Razor Pages and standard Razor output encoding when displaying user-controlled values.

The inspected application views were reviewed for unsafe HTML rendering, including `Html.Raw` and unsafe JavaScript interpolation.

A basic input validation utility is included in the project. It is not a comprehensive XSS defence and is not used as the primary protection mechanism.

Manual testing included script-like input during registration and login.

**Testing limitation:** The automated input utility tests do not constitute comprehensive browser-based XSS testing. Razor output encoding remains the primary protection for rendered user input.

## 8. Error Handling and Logging

The application uses exception handling around relevant database operations.

Unexpected errors are logged using ASP.NET Core logging rather than exposing detailed exception information to users.

Duplicate username and email errors are handled with user-friendly messages.

Sensitive implementation details are not intentionally exposed through validation or authentication responses.

## 9. Automated Testing

The project includes an xUnit test project named `SafeVault.Tests`.

The automated test suite contains **21 passing tests** across four categories.

| Test category | Tests |
|---|---:|
| Registration validation | 8 |
| AuthService and BCrypt password handling | 6 |
| InputValidator utility | 3 |
| Authorisation integration tests | 4 |
| **Total** | **21** |

### Registration validation tests

Tests cover required fields, username length and format, email validation and password requirements.

### Authentication service tests

Tests cover password hashing, password verification, incorrect passwords and user authentication outcomes.

These tests use an in-memory fake repository rather than a live SQL Server database.

### Input validation utility tests

Tests cover script-like input, normal usernames and empty input.

These tests exercise the utility method and do not prove comprehensive XSS protection.

### Authorisation integration tests

Tests cover:

- Anonymous users attempting to access the Admin page.
- Standard users attempting to access the Admin page.
- Admin users accessing the Admin page.
- Authenticated standard users accessing the Welcome page.

The integration tests use a test authentication handler to simulate roles.

### Test results

**21 passed, 0 failed.**

The test suite provides automated coverage of the implemented validation, authentication service and authorisation scenarios. It is not a substitute for full penetration testing or production security assessment.

## 10. Project Structure

```text
SafeVault/
│
├── SafeVault/
│   ├── Models/
│   ├── Repositories/
│   ├── Services/
│   ├── Security/
│   ├── Pages/
│   ├── wwwroot/
│   ├── Program.cs
│   └── appsettings.json
│
├── SafeVault.Tests/
│   ├── AuthServiceTests.cs
│   ├── AuthorizationTests.cs
│   ├── RegistrationValidationTests.cs
│   ├── TestAuthHandler.cs
│   ├── SafeVaultWebApplicationFactory.cs
│   └── UnitTest1.cs
│
├── SafeVault.slnx
├── README.md
└── .gitignore
```

## 11. Running the Application

1. Clone the repository.
2. Open `SafeVault.slnx` in Visual Studio.
3. Ensure SQL Server LocalDB is installed.
4. Configure the database connection string in `appsettings.json` for your local environment.
5. Create the `Users` table and required columns and unique indexes.
6. Restore NuGet packages.
7. Build and run the SafeVault project.

To run the automated tests, open Test Explorer in Visual Studio and select **Run All Tests**.

## 12. Microsoft Copilot Contribution

Microsoft Copilot was used during development to assist with:

- Reviewing secure coding practices.
- Identifying potential SQL injection and XSS risks.
- Improving server-side input validation.
- Reviewing authentication and authorisation implementation.
- Supporting test creation and code improvements.

The suggested changes were reviewed, implemented and tested as part of the development process.

## 13. Limitations and Future Improvements

Potential future improvements include:

- Comprehensive automated SQL injection and XSS security testing.
- Additional CSRF and security-header verification.
- More extensive integration tests using a real test database.
- Password reset and account recovery functionality.
- Multi-factor authentication.
- Production-ready secret management and deployment configuration.
- Security logging, monitoring and audit trails.

## 14. Conclusion

SafeVault demonstrates the implementation of key security principles in an ASP.NET Core application, including server-side validation, parameterised SQL queries, password hashing, cookie-based authentication and role-based authorisation.

The project combines practical implementation, manual security checks and automated testing to demonstrate an understanding of secure application development.