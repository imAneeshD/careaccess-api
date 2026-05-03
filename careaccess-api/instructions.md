# CareAccess – Project Description

## 🧠 About the Project

CareAccess is a **role-based healthcare management system** designed to manage patients, medical data, and user access in a secure and structured way.

The system is built around a **hierarchical access model**, where different types of users interact with the platform based on their roles and permissions.

---

## 👥 User Roles & Access

### 🔑 Super Admin

* Has **full control over the entire system**
* Can:

  * Manage all organizations (if multi-tenant)
  * View and access all patient records
  * Create, update, and delete users
  * Define roles and permissions
  * Monitor system activity (audit logs)

---

### 🛠️ Admin

* Manages operations within a specific organization or unit
* Can:

  * Create and manage users (Doctors, Nurses, Staff)
  * Assign roles and permissions
  * Control access to modules
  * View reports and operational data

---

### 👨‍⚕️ Doctor

* Handles patient-related activities
* Can:

  * Add and manage patient records
  * Access assigned patients only
  * Create and update **EHR (Electronic Health Records)**
  * Add prescriptions and treatment notes
  * Review medical reports

---

### 👩‍⚕️ Nurse / Staff

* Limited access role
* Can:

  * View patient details
  * Assist in updating basic records
  * Access assigned modules only

---

### 🧪 Lab Technician

* Focused on diagnostics
* Can:

  * Upload lab reports
  * Update test results
  * Access only relevant patient data

---

## 🏥 Core Functionalities

### 👤 User & Role Management

* Admins can:

  * Create users
  * Assign roles
  * Define custom permissions
* Supports **fine-grained access control**

---

### 🧑‍🤝‍🧑 Patient Management

* Add new patients
* Maintain patient profiles:

  * Personal details
  * Medical history
  * Assigned doctor

---

### 📄 Electronic Health Records (EHR)

* Store:

  * Diagnoses
  * Treatment plans
  * Clinical notes
* Maintain complete patient history

---

### 💊 Prescription Management

* Doctors can:

  * Create prescriptions
  * Track medications
  * Update treatment progress

---

### 🧾 Medical Reports

* Upload lab results and reports
* Restrict access based on role
* Mark reports as finalized

---

### 🔐 Access Control

* Role-based + permission-based system
* Ensure users only access:

  * Allowed modules
  * Authorized patient data

---

### 📊 Audit & Activity Logs

* Track:

  * User actions
  * Data access
  * Record modifications
* Useful for compliance and debugging

---

## 🌍 Real-World Features

* **Multi-Organization Support**

  * Different hospitals/clinics under one system

* **Doctor–Patient Assignment**

  * Doctors can only view their assigned patients

* **Module-Based Access**

  * Enable/disable features per role

* **Search & Filtering**

  * Quickly find patients, reports, users

* **Data Privacy Controls**

  * Sensitive data visibility restrictions

* **Soft Delete & Recovery**

  * Prevent permanent data loss

* **Notifications (Optional)**

  * Alerts for:

    * New reports
    * Patient updates
    * Role changes

---

## 🎯 Goal

The goal of CareAccess is to simulate a **real-world healthcare system** that:

* Manages sensitive medical data securely
* Supports multiple user roles with controlled access
* Provides a scalable and maintainable architecture
* Reflects real enterprise-level application behavior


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
