namespace ZOOZoo.Application.Services
{
    public sealed record CheckInteractionResponse(bool IsAllowed, string? DenialReason);
}