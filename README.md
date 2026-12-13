# Application and CV Storage API

A coursework REST API for storing resumes and vacancies and managing job applications and employer offers. Built with ASP.NET Core, Entity Framework Core, and Microsoft SQL Server.

The project focuses on OOP, dependency injection, relational data modeling, and separation between presentation, business logic, and data access. It is an educational implementation with deliberate simplifications.

## Features

- Registration for Employees and Employers.
- Login with JWT bearer authentication.
- Resume and vacancy CRUD with role and ownership checks.
- Resume filtering by position and vacancy search by title or description.
- Employee applications and employer offers.
- Recipient-only acceptance or rejection.
- Owner-only application lists.
- Database-enforced unique emails and resume–vacancy pairs.
- Cascade deletion of applications when their resume or vacancy is deleted.

## Technology

- C# and .NET 10.
- ASP.NET Core controller-based Web API.
- Entity Framework Core 10 with the SQL Server provider and migrations.
- Microsoft SQL Server.
- JWT bearer authentication with signed, expiring tokens.
- Bruno/Postman-compatible HTTP requests for manual testing.

## Architecture

```text
HTTP request
    ↓
PresentationLayer: controllers, DTOs, identity claims, HTTP responses
    ↓
BusinessLayer: validation, roles, ownership, application state transitions
    ↓
DataAccessLayer: repositories, EF queries, persistence, SQL error translation
    ↓
Microsoft SQL Server
```

Controllers receive requests and call services. Services apply rules and coordinate repositories. Repositories use EF to query or save entities. Results return through the same layers to the client.

Interfaces and constructor injection connect these components. Business services, repositories, and the EF context are scoped; the token service is a singleton. DI registrations are declared in the layers' `Extensions.cs` files.

```text
ApplicationAndCvStorage/
├── ApplicationAndCvStorage.slnx
├── PresentationLayer/
│   ├── WebApi.cs
│   ├── Authentication/
│   ├── UserEndpoints/
│   ├── ResumeEndpoints/
│   ├── VacancyEndpoints/
│   └── ApplicationEndpoints/
├── BusinessLayer/
│   ├── Authentication/
│   ├── Exceptions/
│   └── Services/
├── DataAccessLayer/
│   ├── AppContext.cs
│   ├── Entities/
│   ├── ModelBuilderFromEntity/
│   ├── TableOperationsRepository/
│   ├── DatabaseExceptions/
│   └── Migrations/
└── Resources/
    ├── CourseWork.json
    └── CourseWork API Negative tests collection.json
```

The JWT implementation is supplied by PresentationLayer through `ITokenService`, whose contract belongs to BusinessLayer. The business service can request a token without referencing JWT-specific classes.

## Getting started

### Prerequisites

- .NET 10 SDK.
- A running SQL Server instance accessible from the API.
- EF Core CLI tools compatible with the project's EF Core version.
- Bruno, Postman, or another HTTP client.

Run the following commands from the directory containing `ApplicationAndCvStorage.slnx`.

### 1. Configure SQL Server

The connection is currently configured directly in [DataAccessLayer/Extensions.cs](DataAccessLayer/Extensions.cs), inside `AddDataAccess`.

The supplied configuration targets:

| Setting | Value |
|---|---|
| Server | `tcp:127.0.0.1,1443` |
| Database | `CvStorageDb` |
| Authentication | SQL Server authentication |
| Certificate setting | `TrustServerCertificate=True` for local development |

Adjust the server, port, credentials, and database for your environment. The API does **not** currently read a `ConnectionStrings` entry from appsettings, so adding one alone will not change the connection.

Use local development credentials and avoid publishing real credentials. No database password is repeated in this README.

### 2. Restore and build

```bash
dotnet restore ApplicationAndCvStorage.slnx
dotnet build ApplicationAndCvStorage.slnx
```

### 3. Apply the existing migration

If `dotnet ef` is not installed:

```bash
dotnet tool install --global dotnet-ef --version 10.0.13
```

Apply the migration to the configured SQL Server instance. On Linux/macOS:

```bash
ASPNETCORE_ENVIRONMENT=Development dotnet ef database update \
  --project DataAccessLayer \
  --startup-project PresentationLayer
```

In PowerShell:

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet ef database update --project DataAccessLayer --startup-project PresentationLayer
```

DataAccessLayer contains the context and migrations; PresentationLayer supplies startup configuration. Development mode allows the local fallback JWT key during startup. The command changes the configured database, so check that the connection points to your coursework database first.

No new migration is needed simply to run the project. Applying migrations is an explicit setup step; startup does not apply them automatically.

### 4. Start the API

```bash
dotnet run --project PresentationLayer --launch-profile http
```

Default development base URL:

```text
http://localhost:5036
```

The HTTP launch profile sets the environment to Development. The optional HTTPS profile uses `https://localhost:7215` and requires an appropriate local development certificate.

There is no homepage or mapped Swagger UI. Opening `/` in a browser can return 404 while the API is working. Send a request to a documented API route with the appropriate HTTP method.

## Authentication

### Register

`POST /api/auth/register`

```json
{
  "email": "employee@example.com",
  "password": "coursework-example",
  "role": "Employee"
}
```

Allowed public roles are exactly `Employee` and `Employer`. Successful registration returns 201. A duplicate email returns 409.

Administrator accounts must be provisioned separately; there is no public administrator-registration or role-management endpoint.

### Log in

`POST /api/auth/login`

```json
{
  "email": "employee@example.com",
  "password": "coursework-example"
}
```

Successful response:

```json
{
  "accessToken": "<signed JWT>",
  "expiresAtUtc": "<UTC expiration timestamp>"
}
```

Unknown email and incorrect password both return 401 with the same credential-failure message. Login does not accept a role: identity and role come from the stored user.

Send the access token on subsequent requests:

```http
Authorization: Bearer <accessToken>
```

All resume, vacancy, and application routes require authentication. Registration and login allow anonymous requests.

### JWT configuration

Tokens expire after 60 minutes and contain user ID (`sub`), role (`role`), and token identifier (`jti`). Validation checks the signing algorithm, signature, issuer, audience, and lifetime.

| Configuration key | Default/behavior |
|---|---|
| `Jwt:Issuer` | `ApplicationAndCvStorage` |
| `Jwt:Audience` | `ApplicationAndCvStorage.Client` |
| `Jwt:SigningKey` | Optional in Development; required otherwise; at least 32 UTF-8 bytes |

In Development, an omitted signing key generates a random key once per process. Restarting the API then invalidates previously issued tokens; log in again.

To preserve tokens across restarts, supply a randomly generated secret through a secret configuration provider or the environment variable `Jwt__SigningKey`. Do not commit signing secrets.

## Roles and permissions

| Operation | Employee | Employer | Administrator |
|---|---|---|---|
| View resumes/vacancies | Yes | Yes | Yes |
| Create resume | Yes | No | Yes |
| Edit resume | Own only | No | No |
| Delete resume | Own only | No | Any |
| Create vacancy | No | Yes | Yes |
| Edit vacancy | No | Own only | No |
| Delete vacancy | No | Own only | Any |
| Send EmployeeApplication | Own resume | No | No |
| Send EmployerOffer | No | Own vacancy | No |
| Respond to EmployeeApplication | No | Recipient vacancy owner | No |
| Respond to EmployerOffer | Recipient resume owner | No | No |
| View an entry's application list | Owner only | Owner only | Owner only |

Created resumes/vacancies belong to the authenticated caller. Ownership is read from validated claims and assigned by the service, not accepted from request JSON.

Administrators own entries they create but cannot edit them. Applications and offers cannot target administrator-owned entries. Administrators have no bypass for another owner's application list.

## Endpoints

### Authentication

| Method | Route | Success |
|---|---|---|
| POST | `/api/auth/register` | 201 |
| POST | `/api/auth/login` | 200 with token |

### Resumes

| Method | Route | Success |
|---|---|---|
| GET | `/api/resumes` | 200 with array |
| GET | `/api/resumes/{id}` | 200 with resume |
| POST | `/api/resumes` | 201 with resume and Location |
| PUT | `/api/resumes/{id}` | 204 |
| DELETE | `/api/resumes/{id}` | 204 |

POST/PUT body:

```json
{
  "position": "Junior C# Developer",
  "description": "Experience with ASP.NET Core and SQL Server"
}
```

Both fields must contain text and are trimmed before saving. PUT replaces both editable fields; it does not transfer ownership.

Query parameters:

- `position`: substring filter on Position.
- `sort`: `id` or `position`, ascending. Default is `id`; position sorting uses ID to break ties.

Example:

```http
GET /api/resumes?position=Developer&sort=position
```

### Vacancies

| Method | Route | Success |
|---|---|---|
| GET | `/api/vacancies` | 200 with array |
| GET | `/api/vacancies/{id}` | 200 with vacancy |
| POST | `/api/vacancies` | 201 with vacancy and Location |
| PUT | `/api/vacancies/{id}` | 204 |
| DELETE | `/api/vacancies/{id}` | 204 |

POST/PUT body:

```json
{
  "title": "Junior C# Developer",
  "description": "A vacancy for an ASP.NET Core project"
}
```

Both fields must contain text and are trimmed before saving.

Query parameters:

- `search`: substring match in Title **or** Description.
- `sort`: `id` or `title`, ascending. Default is `id`; title sorting uses ID to break ties.

Example:

```http
GET /api/vacancies?search=ASP.NET&sort=title
```

`sort=position` is not supported for vacancies and returns 400. SQL Server's collation determines search case sensitivity. Unsupported sort values return 400 for both list endpoints.

### Applications and offers

| Method | Route | Success |
|---|---|---|
| POST | `/api/applications` | 201 with application |
| PATCH | `/api/applications/{id}` | 204 |
| GET | `/api/resumes/{id}/applications` | 200 with array, owner only |
| GET | `/api/vacancies/{id}/applications` | 200 with array, owner only |

Create an employee application with an Employee token:

```json
{
  "resumeId": 1,
  "vacancyId": 2,
  "type": "EmployeeApplication"
}
```

The Employee must own the resume; the vacancy must belong to an Employer.

Create an employer offer with an Employer token:

```json
{
  "resumeId": 3,
  "vacancyId": 2,
  "type": "EmployerOffer"
}
```

The Employer must own the vacancy; the resume must belong to an Employee.

New records start as Pending with a server-generated UTC CreatedAt and null FinishedAt. Only the recipient may respond:

```json
{
  "status": "Accepted"
}
```

Or send `Rejected`. These are the only permitted decisions:

```text
Pending → Accepted
Pending → Rejected
```

A final decision cannot be changed or repeated. The response sets FinishedAt. A conditional database update prevents a response from overwriting a record that is no longer Pending.

Only one record may exist per `(ResumeId, VacancyId)` pair, regardless of type or final status. Rejected records still occupy that pair. Duplicate creation and repeated/finalized decisions return 409.

Lists include both types and all statuses for the owned entry. A sender can view the record through their own entry's list, but cannot access the recipient's entire list.

## Database model

```mermaid
erDiagram
    USER ||--o{ RESUME : owns
    USER ||--o{ VACANCY : owns
    RESUME ||--o{ APPLICATION : participates_in
    VACANCY ||--o{ APPLICATION : participates_in
```

- User stores Email, PasswordHash, and Role; Email has a unique index and a 100-character limit.
- Resume stores Position, Description, and OwnerId.
- Vacancy stores Title, Description, and OwnerId.
- Application links one resume and vacancy and stores Type, Status, CreatedAt, and nullable FinishedAt.
- A composite unique index prevents duplicate resume–vacancy pairs.
- Deleting a resume/vacancy cascades to its applications.
- User deletion is restricted while owned resumes/vacancies remain. There is no user-deletion API endpoint.

Relationships and constraints are configured in `DataAccessLayer/ModelBuilderFromEntity`; migrations describe the SQL schema.

## HTTP results

| Status | Meaning |
|---|---|
| 200 | Successful read/login; an empty list is `[]` |
| 201 | Resource created |
| 204 | Update/delete/decision saved, without a response body |
| 400 | Invalid body, field value, type, status, or sort option |
| 401 | Invalid credentials or missing/invalid authentication |
| 403 | Authenticated caller lacks role, ownership, or recipient permission |
| 404 | Requested record does not exist |
| 409 | Unique-value conflict or an application state conflict |

Checks run in a defined order. A caller whose role cannot perform an operation can receive 403 before the record is looked up, even for a missing ID. Unexpected database failures are not treated as credential failures or duplicates.

## Testing with Bruno or Postman

The [Resources](Resources) directory contains two Postman Collection v2.1 JSON exports:

- [Main collection](Resources/CourseWork.json).
- [Negative cases](<Resources/CourseWork API Negative tests collection.json>).

Use the client's Postman-collection importer, or recreate the requests in Bruno. Configure:

| Variable | Value |
|---|---|
| `server-url` | `http://localhost:5036` |
| `Token` | Token for the caller being tested |
| `ResumeId` | ID of an existing test resume |
| `VacancyId` | ID of an existing test vacancy |
| `ApplicationId` | ID returned after application creation |

The negative collection has additional credential/registration variables and MissingId. Set them for your test accounts; use an ID known not to exist for missing-record cases.

**Collection corrections:** the current main export still contains vacancy `sort=position`; change that request to `sort=title`. Replace explanatory body values such as `Rejected or Accepted` with one real status. Replace search/filter placeholders with actual text, or remove them to list all records.

Suggested verification sequence:

1. Register one Employee and one Employer; log in as each and keep both tokens.
2. Create a resume with the Employee token and a vacancy with the Employer token.
3. Verify list/get/update permissions, including denied mutations using another account's token.
4. Send EmployeeApplication for those IDs; confirm Pending and null FinishedAt.
5. Read the record through each owner's respective list.
6. Repeat the pair and expect 409.
7. Attempt a decision as sender and expect 403; answer as recipient and expect 204.
8. Read again to verify the final status and finish time; repeat the decision and expect 409.
9. Use a fresh pair to test EmployerOffer, answered by the Employee recipient.
10. Test missing tokens, invalid bodies, absent records, and wrong owners.
11. Delete disposable parent entries and check that related applications disappear from the remaining parent's list.

These requests can create, update, or delete data. Use a development database and test accounts. Collections depend on caller role, ownership, and existing data; arbitrary request ordering or a single token will not make every test valid.

The repository does not contain a dedicated automated test project. These collections provide the checked-in manual testing workflow.

## Coursework scope

This implementation prioritizes EF, OOP, DI, and layer separation:

- Passwords use SHA3-256 followed by Base64 as an explicit demonstration simplification. This is not suitable for real password storage.
- SQL connection settings are currently in source rather than external secret configuration.
- There are no refresh tokens, individual-token revocation, password reset, or logout endpoint.
- Existing tokens retain their claims until expiration or signing-key change; database role changes do not automatically revoke them.
- Lists have no pagination; search/sorting and validation are intentionally basic.
- There is no frontend, administrator provisioning endpoint, or deployed identity provider.

The application is intended for coursework demonstration, not production deployment.
