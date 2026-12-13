using ZOOZoo.Domain.Enums;

namespace ZOOZoo.Application.Services
{
    public sealed record ChangeEmployeeRoleResponse(int EmployeeId, EmployeeRole RoleName);
}