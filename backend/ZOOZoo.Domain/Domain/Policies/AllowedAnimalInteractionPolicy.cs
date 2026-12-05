using ZOOZoo.Domain.Entities;
using ZOOZoo.Domain.Enums;

namespace ZOOZoo.Domain.Policies
{
    public sealed class AllowedAnimalInteractionPolicy : IAnimalInteractionPolicy
    {
        public bool IsAllowed(Zone zone)
        {
            ArgumentNullException.ThrowIfNull(zone);

            return zone.InteractionPolicyCode == InteractionPolicy.Allowed;
        }
    }
}