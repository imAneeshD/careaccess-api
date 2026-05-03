using CareAccess.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CareAccess.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<User> Users { get; }
    DbSet<Role> Roles { get; }
    DbSet<Permission> Permissions { get; }
    DbSet<RolePermission> RolePermissions { get; }
    DbSet<Patient> Patients { get; }
    DbSet<MedicalReport> MedicalReports { get; }
    DbSet<AuditLog> AuditLogs { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
