using CareAccess.Application.Common.Interfaces;
using CareAccess.Domain.Entities;
using MediatR;

namespace CareAccess.Application.Features.Patients.Commands;

public record CreatePatientCommand(string Name, Guid DoctorId) : IRequest<Guid>;

public class CreatePatientCommandHandler : IRequestHandler<CreatePatientCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public CreatePatientCommandHandler(IApplicationDbContext context)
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
