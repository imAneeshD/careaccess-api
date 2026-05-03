using CareAccess.Application.Common.Interfaces;
using CareAccess.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using CareAccess.Application.Common.DTOs;

namespace CareAccess.Application.Features.Users;

public record CreateUserCommand(string Name, string Email, Guid RoleId) : IRequest<Guid>;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public CreateUserCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Email = request.Email,
            RoleId = request.RoleId
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync(cancellationToken);

        return user.Id;
    }
}

public record AssignRoleCommand(Guid UserId, Guid RoleId) : IRequest<bool>;

public class AssignRoleCommandHandler : IRequestHandler<AssignRoleCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public AssignRoleCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(AssignRoleCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.Users.FindAsync(new object[] { request.UserId }, cancellationToken);
        if (user == null) return false;

        user.RoleId = request.RoleId;
        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}

public record GetUsersQuery() : IRequest<List<UserDto>>;

public class GetUsersQueryHandler : IRequestHandler<GetUsersQuery, List<UserDto>>
{
    private readonly IApplicationDbContext _context;

    public GetUsersQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<UserDto>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
    {
        return await _context.Users
            .Include(u => u.Role)
            .Select(u => new UserDto(u.Id, u.Name, u.Email, u.Role.Name))
            .ToListAsync(cancellationToken);
    }
}
