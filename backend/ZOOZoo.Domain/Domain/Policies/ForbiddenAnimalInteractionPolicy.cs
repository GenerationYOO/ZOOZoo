using ZOOZoo.Domain.Entities;

namespace ZOOZoo.Domain.Policies
{
    public sealed class ForbiddenAnimalInteractionPolicy : IAnimalInteractionPolicy
    {
        public bool IsAllowed(Zone zone)
        {
            ArgumentNullException.ThrowIfNull(zone);

            return false;
        }
    }
}