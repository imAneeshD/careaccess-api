using CareAccess.Domain.Entities;

namespace CareAccess.Application.Common.Interfaces;

public interface IJwtProvider
{
    string Generate(User user);
}
