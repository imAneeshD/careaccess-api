namespace CareAccess.Application.Common.DTOs;

public record UserDto(Guid Id, string Name, string Email, string Role);
public record RoleDto(Guid Id, string Name);
public record PatientDto(Guid Id, string Name, string Status, string LastVisit, Guid AssignedDoctorId);
public record ReportDto(Guid Id, Guid PatientId, string Name, string PatientName, string Date, string Type, string Status, bool IsFinalized);
