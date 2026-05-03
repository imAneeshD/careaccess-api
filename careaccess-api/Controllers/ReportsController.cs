using CareAccess.Application.Features.Reports;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CareAccess.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ReportsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        return Ok(await _mediator.Send(new GetReportsQuery()));
    }

    [HttpPost]
    public async Task<IActionResult> Upload([FromBody] UploadReportCommand command)
    {
        return Ok(await _mediator.Send(command));
    }

    [HttpPost("{id}/finalize")]
    public async Task<IActionResult> Finalize(Guid id)
    {
        var result = await _mediator.Send(new FinalizeReportCommand(id));
        return result ? Ok() : NotFound();
    }
}
