using ZOOZoo.Domain.Enums;

namespace ZOOZoo.Application.Services
{
    public sealed record CheckEmployeeOperationRequest
    {
        public required int EmployeeId { get; init; }
        public required EmployeeOperation Operation { get; init; }
    }
}