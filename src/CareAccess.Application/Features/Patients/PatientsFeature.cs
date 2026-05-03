using CareAccess.Application.Common.Interfaces;
using CareAccess.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using CareAccess.Application.Common.DTOs;

namespace CareAccess.Application.Features.Patients;

public record AssignDoctorCommand(Guid PatientId, Guid DoctorId) : IRequest<bool>;

public class AssignDoctorCommandHandler : IRequestHandler<AssignDoctorCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public AssignDoctorCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(AssignDoctorCommand request, CancellationToken cancellationToken)
    {
        var patient = await _context.Patients.FindAsync(new object[] { request.PatientId }, cancellationToken);
        if (patient == null) return false;

        patient.AssignedDoctorId = request.DoctorId;
        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}

public record GetPatientsQuery() : IRequest<List<PatientDto>>;

public class GetPatientsQueryHandler : IRequestHandler<GetPatientsQuery, List<PatientDto>>
{
    private readonly IApplicationDbContext _context;

    public GetPatientsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<PatientDto>> Handle(GetPatientsQuery request, CancellationToken cancellationToken)
    {
        return await _context.Patients
            .Select(p => new PatientDto(p.Id, p.Name, "Stable", DateTime.UtcNow.ToString("yyyy-MM-dd"), p.AssignedDoctorId))
            .ToListAsync(cancellationToken);
    }
}

public record GetPatientByIdQuery(Guid Id) : IRequest<PatientDto?>;

public class GetPatientByIdQueryHandler : IRequestHandler<GetPatientByIdQuery, PatientDto?>
{
    private readonly IApplicationDbContext _context;

    public GetPatientByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PatientDto?> Handle(GetPatientByIdQuery request, CancellationToken cancellationToken)
    {
        var p = await _context.Patients.FindAsync(new object[] { request.Id }, cancellationToken);
        if (p == null) return null;

        return new PatientDto(p.Id, p.Name, "Stable", DateTime.UtcNow.ToString("yyyy-MM-dd"), p.AssignedDoctorId);
    }
}
