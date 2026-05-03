using CareAccess.Application.Features.Auth;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CareAccess.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var response = await _mediator.Send(request);
        return response.Success ? Ok(response) : Unauthorized();
    }

    [HttpPost("logout")]
    public IActionResult Logout()
    {
        // Stateless JWT logout is handled on the client by deleting the token.
        // This endpoint can be used for logging or server-side session cleanup if needed.
        return Ok(new { message = "Logged out successfully" });
    }
}
