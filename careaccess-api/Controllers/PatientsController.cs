using CareAccess.Application.Features.Patients;
using CareAccess.Application.Features.Patients.Commands;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CareAccess.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class PatientsController : ControllerBase
{
    private readonly IMediator _mediator;

    public PatientsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        return Ok(await _mediator.Send(new GetPatientsQuery()));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _mediator.Send(new GetPatientByIdQuery(id));
        return result != null ? Ok(result) : NotFound();
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePatientCommand command)
    {
        return Ok(await _mediator.Send(command));
    }

    [HttpPost("{id}/assign-doctor")]
    public async Task<IActionResult> AssignDoctor(Guid id, [FromBody] Guid doctorId)
    {
        var result = await _mediator.Send(new AssignDoctorCommand(id, doctorId));
        return result ? Ok() : NotFound();
    }
}
