using ZOOZoo.Domain.Enums;

namespace ZOOZoo.Application.Services
{
    public sealed record ChangeEmployeeRoleRequest
    {
        public required int EmployeeId { get; init; }
        public required EmployeeRole NewRole { get; init; }
    }
}