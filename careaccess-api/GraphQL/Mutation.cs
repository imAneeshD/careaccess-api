using CareAccess.Application.Features.Auth;
using CareAccess.Application.Features.Patients;
using CareAccess.Application.Features.Patients.Commands;
using CareAccess.Application.Features.Reports;
using CareAccess.Application.Features.Users;
using MediatR;

namespace CareAccess.API.GraphQL;

public class Mutation
{
    public async Task<LoginResponse> Login(LoginRequest input, [Service] IMediator mediator)
        => await mediator.Send(input);

    public async Task<Guid> CreateUser(CreateUserCommand input, [Service] IMediator mediator)
        => await mediator.Send(input);

    public async Task<bool> AssignRole(AssignRoleCommand input, [Service] IMediator mediator)
        => await mediator.Send(input);

    public async Task<Guid> CreatePatient(CreatePatientCommand input, [Service] IMediator mediator)
        => await mediator.Send(input);

    public async Task<bool> AssignDoctor(AssignDoctorCommand input, [Service] IMediator mediator)
        => await mediator.Send(input);

    public async Task<Guid> UploadReport(UploadReportCommand input, [Service] IMediator mediator)
        => await mediator.Send(input);

    public async Task<bool> FinalizeReport(Guid id, [Service] IMediator mediator)
        => await mediator.Send(new FinalizeReportCommand(id));
}
