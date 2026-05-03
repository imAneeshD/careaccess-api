using CareAccess.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CareAccess.Application.Features.Auth;

public record LoginRequest(string Email, string Password) : IRequest<LoginResponse>;
public record LoginResponse(bool Success, string Token, string Name, string Role);

public class LoginHandler : IRequestHandler<LoginRequest, LoginResponse>
{
    private readonly IApplicationDbContext _context;
    private readonly IJwtProvider _jwtProvider;

    public LoginHandler(IApplicationDbContext context, IJwtProvider jwtProvider)
    {
        _context = context;
        _jwtProvider = jwtProvider;
    }

    public async Task<LoginResponse> Handle(LoginRequest request, CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Email == request.Email && u.PasswordHash == request.Password, cancellationToken);

        if (user == null)
        {
            return new LoginResponse(false, string.Empty, string.Empty, string.Empty);
        }

        var token = _jwtProvider.Generate(user);
        return new LoginResponse(true, token, user.Name, user.Role.Name);
    }
}
