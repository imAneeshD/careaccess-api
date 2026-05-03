using CareAccess.Application.Common.Interfaces;
using CareAccess.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using CareAccess.Application.Common.DTOs;

namespace CareAccess.Application.Features.Users;

public record CreateUserCommand(string Name, string Email, string RoleId) : IRequest<Guid>;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public CreateUserCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        Guid roleId;
        if (!Guid.TryParse(request.RoleId, out roleId))
        {
            // Fallback: Try to find role by name if ID is not a GUID
            var role = await _context.Roles.FirstOrDefaultAsync(r => r.Name == request.RoleId, cancellationToken);
            if (role != null)
            {
                roleId = role.Id;
            }
            else
            {
                // If still not found, try to find ANY role or throw better error
                role = await _context.Roles.FirstOrDefaultAsync(cancellationToken);
                roleId = role?.Id ?? Guid.Empty;
            }
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Email = request.Email,
            RoleId = roleId
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync(cancellationToken);

        return user.Id;
    }
}

public record AssignRoleCommand(string UserId, string RoleId) : IRequest<bool>;

public class AssignRoleCommandHandler : IRequestHandler<AssignRoleCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public AssignRoleCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(AssignRoleCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.Users.FindAsync(new object[] { Guid.Parse(request.UserId) }, cancellationToken);
        if (user == null) return false;

        user.RoleId = Guid.Parse(request.RoleId);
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

public record GetRolesQuery() : IRequest<List<RoleDto>>;

public class GetRolesQueryHandler : IRequestHandler<GetRolesQuery, List<RoleDto>>
{
    private readonly IApplicationDbContext _context;

    public GetRolesQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<RoleDto>> Handle(GetRolesQuery request, CancellationToken cancellationToken)
    {
        return await _context.Roles
            .Select(r => new RoleDto(r.Id, r.Name))
            .ToListAsync(cancellationToken);
    }
}
