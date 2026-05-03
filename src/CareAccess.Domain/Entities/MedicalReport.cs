using System;

namespace CareAccess.Domain.Entities;

public class MedicalReport
{
    public Guid Id { get; set; }
    public Guid PatientId { get; set; }
    public Patient Patient { get; set; } = null!;
    public Guid CreatedBy { get; set; }
    public bool IsFinalized { get; set; }
}
