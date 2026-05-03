using CareAccess.Application.Common.DTOs;
using CareAccess.Application.Features.Patients;
using CareAccess.Application.Features.Reports;
using CareAccess.Application.Features.Users;
using MediatR;

namespace CareAccess.API.GraphQL;

public class Query
{
    public async Task<IEnumerable<UserDto>> GetUsers([Service] IMediator mediator)
        => await mediator.Send(new GetUsersQuery());

    public async Task<IEnumerable<PatientDto>> GetPatients([Service] IMediator mediator)
        => await mediator.Send(new GetPatientsQuery());

    public async Task<PatientDto?> GetPatientById(Guid id, [Service] IMediator mediator)
        => await mediator.Send(new GetPatientByIdQuery(id));

    public async Task<IEnumerable<ReportDto>> GetReports([Service] IMediator mediator)
        => await mediator.Send(new GetReportsQuery());

    public async Task<IEnumerable<RoleDto>> GetRoles([Service] IMediator mediator)
        => await mediator.Send(new GetRolesQuery());
}
