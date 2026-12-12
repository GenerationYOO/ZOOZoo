namespace ZOOZoo.Application.Services
{
    public sealed record CheckAccessResponse(bool IsAllowed, string? DenialReason);
}
