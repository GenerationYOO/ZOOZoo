using ZOOZoo.Domain.Entities;
using ZOOZoo.Domain.Enums;

namespace ZOOZoo.Domain.Policies
{
    public static class AnimalInteractionPolicyResolver
    {
        private static readonly IAnimalInteractionPolicy AllowedPolicy = new AllowedAnimalInteractionPolicy();
        private static readonly IAnimalInteractionPolicy ForbiddenPolicy = new ForbiddenAnimalInteractionPolicy();

        public static bool IsAllowed(Zone zone)
        {
            ArgumentNullException.ThrowIfNull(zone);

            return zone.InteractionPolicyCode switch
            {
                InteractionPolicy.Allowed => AllowedPolicy.IsAllowed(zone),
                InteractionPolicy.Forbidden => ForbiddenPolicy.IsAllowed(zone),
                _ => false
            };
        }
    }
}