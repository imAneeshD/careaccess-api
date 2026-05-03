using System;

namespace CareAccess.Domain.Entities;

public class Patient
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid AssignedDoctorId { get; set; }
    public Guid CreatedBy { get; set; }
}
