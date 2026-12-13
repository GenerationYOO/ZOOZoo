namespace ZOOZoo.Application.Services
{
    public sealed record CheckEmployeeOperationResponse(bool IsAllowed, string? DenialReason);
}