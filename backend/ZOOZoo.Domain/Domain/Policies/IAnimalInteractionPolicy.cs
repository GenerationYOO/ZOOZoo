using ZOOZoo.Domain.Entities;

namespace ZOOZoo.Domain.Policies
{
    public interface IAnimalInteractionPolicy
    {
        bool IsAllowed(Zone zone);
    }
}