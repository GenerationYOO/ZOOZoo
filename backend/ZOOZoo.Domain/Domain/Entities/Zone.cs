using ZOOZoo.Domain.Enums;
using ZOOZoo.Domain.ValueObjects;

namespace ZOOZoo.Domain.Entities
{
    public class Zone
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public AccessPolicy AccessPolicyCode { get; set; }
        public InteractionPolicy InteractionPolicyCode { get; set; }
        public AccessLevel RequiredAccessLevel { get; set; }
        public int MinVisitorAge { get; set; }
        public OpeningHours OpeningHours { get; set; } = new(TimeOnly.MinValue, TimeOnly.MinValue);
        public bool IsAvailable { get; set; }

        public ICollection<Animal> Animals { get; set; } = new List<Animal>();

        public bool IsOpenAt(TimeOnly time) =>
            IsAvailable && OpeningHours.Contains(time);

        public bool CanAcceptVisitor(Visitor visitor, AccessLevel ticketAccessLevel, DateOnly date)
        {
            ArgumentNullException.ThrowIfNull(visitor);

            var birthDate = visitor.BirthDate;
            if (birthDate > date)
                return false;

            var age = date.Year - birthDate.Year;
            // В невисокосный год AddYears переносит день рождения с 29 на 28 февраля.
            if (birthDate.AddYears(age) > date)
                age--;

            return age >= MinVisitorAge
                && Enum.IsDefined(ticketAccessLevel)
                && Enum.IsDefined(RequiredAccessLevel)
                && ticketAccessLevel >= RequiredAccessLevel;
        }
    }

    public enum AccessPolicy
    {
        Open,
        Restricted,
        StaffOnly
    }

    public enum InteractionPolicy
    {
        Allowed,
        Forbidden
    }
    
}
