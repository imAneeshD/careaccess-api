# CareAccess – Backend Architecture (.NET 8 + CQRS + PostgreSQL)

## 🧠 Overview

Build a **secure, scalable healthcare backend API** for **CareAccess** using:

* ASP.NET Core (.NET 8)
* CQRS Pattern (Command Query Responsibility Segregation)
* MediatR
* Entity Framework Core
* PostgreSQL
* JWT Authentication

The system must support:

* Users, Roles, Permissions (RBAC)
* Patient Management
* Medical Reports
* Audit Logging
* Secure, modular architecture

---

## ⚙️ Tech Stack

* ASP.NET Core Web API (.NET 8)
* MediatR (CQRS)
* Entity Framework Core
* PostgreSQL (Npgsql)
* JWT Authentication

---

## 🧱 Clean Architecture (MANDATORY)

```id="arc1"
src/
├── CareAccess.API              # Controllers / Middleware / DI
├── CareAccess.Application      # CQRS (Commands, Queries, Handlers)
├── CareAccess.Domain           # Entities, Enums
├── CareAccess.Infrastructure   # DbContext, Repositories
```

---

## 🧩 Domain Models

```id="arc2"
User (Id, Name, Email, RoleId)
Role (Id, Name)
Permission (Id, Name)
RolePermission (RoleId, PermissionId)

Patient (Id, Name, AssignedDoctorId, CreatedBy)

MedicalReport (Id, PatientId, CreatedBy, IsFinalized)

AuditLog (Id, UserId, Action, ResourceType, ResourceId, Timestamp)
```

---

## 🧠 CQRS Structure (MANDATORY)

Organize Application layer as:

```id="arc3"
Application/
├── Features/
│   ├── Users/
│   │   ├── Commands/
│   │   ├── Queries/
│   │   ├── Handlers/
│   │   └── DTOs/
│   │
│   ├── Patients/
│   ├── Reports/
```

---

## ✏️ Commands (Write Operations)

Examples:

```text id="arc4"
CreateUserCommand
AssignRoleCommand
CreatePatientCommand
AssignDoctorCommand
UploadReportCommand
FinalizeReportCommand
```

### Rules:

* Modify state
* No return of full entities (return IDs / minimal response)
* Validate input

---

## 📄 Queries (Read Operations)

Examples:

```text id="arc5"
GetUsersQuery
GetPatientsQuery
GetPatientByIdQuery
GetReportsQuery
```

### Rules:

* Read-only
* Can return DTOs
* Optimized queries (no heavy joins)

---

## 🔄 Handler Example

```csharp id="arc6"
public class CreatePatientCommandHandler : IRequestHandler<CreatePatientCommand, Guid>
{
    private readonly AppDbContext _context;

    public CreatePatientCommandHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> Handle(CreatePatientCommand request, CancellationToken cancellationToken)
    {
        var patient = new Patient
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            AssignedDoctorId = request.DoctorId
        };

        _context.Patients.Add(patient);
        await _context.SaveChangesAsync(cancellationToken);

        return patient.Id;
    }
}
```

---

## 🌐 API Layer

Controllers should be **thin**:

```csharp id="arc7"
[ApiController]
[Route("api/patients")]
public class PatientsController : ControllerBase
{
    private readonly IMediator _mediator;

    public PatientsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreatePatientCommand command)
    {
        var id = await _mediator.Send(command);
        return Ok(id);
    }
}
```

---

## 🗄️ Database Configuration (PostgreSQL)

Install packages:

```bash id="arc8"
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL
```

Configure:

```csharp id="arc9"
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
```

---

## 🔐 Authentication (JWT)

* Generate JWT on login
* Include claims:

  * UserId
  * Role
  * Permissions

---

## 🔒 Authorization (RBAC)

### Implement:

* Role-based access
* Permission-based checks

### Example:

```csharp id="arc10"
[Authorize(Roles = "Admin")]
```

---

## 🧠 Advanced Authorization

* Row-level security:

  * Doctor → only their patients
* Enforce in:

  * Handlers (IMPORTANT)
  * NOT just controllers

---

## 📊 Audit Logging

Track:

* Data access
* Data changes

Example fields:

```text id="arc11"
UserId
Action
ResourceType
ResourceId
Timestamp
```

---

## 🧩 Infrastructure Layer

* EF Core DbContext
* Repository pattern (optional)
* External integrations

---

## 🔒 Security Best Practices

* Validate all commands
* Never expose full entities
* Use DTOs
* Enforce authorization in Application layer
* Prevent over-posting attacks

---

## 🚀 Deliverables

* Clean Architecture setup
* CQRS implemented using MediatR
* PostgreSQL integrated
* JWT authentication working
* RBAC enforced
* One module fully working (Patients or Users)

---

## 🧠 Advanced (Optional)

* FluentValidation for commands
* Pipeline behaviors (logging, validation)
* Caching for queries
* Multi-tenancy (TenantId)
* Soft delete

---

## 🎯 Goal

Build a **production-grade backend API** that demonstrates:

* Clean architecture
* CQRS mastery
* Strong security practices
* Scalable PostgreSQL integration
