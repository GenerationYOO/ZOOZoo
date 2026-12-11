using ZOOZoo.Domain.Enums;
using ZOOZoo.Domain.ValueObjects;

namespace ZOOZoo.Domain.Entities
{
    public class Zone
    {
        public const int MaxNameLength = 100;

        private Zone()
        {
            Name = null!;
            OpeningHours = null!;
        }

        public Zone(
            int id,
            string name,
            AccessPolicy accessPolicyCode,
            InteractionPolicy interactionPolicyCode,
            AccessLevel requiredAccessLevel,
            int minVisitorAge,
            OpeningHours openingHours,
            bool isAvailable)
        {
            if (id < 0)
                throw new ArgumentOutOfRangeException(nameof(id), id, "ID не может быть отрицательным.");

            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            if (name.Length > MaxNameLength)
                throw new ArgumentOutOfRangeException(
                    nameof(name), name.Length, $"Название зоны должно содержать не более {MaxNameLength} символов.");

            if (!Enum.IsDefined(accessPolicyCode))
                throw new ArgumentOutOfRangeException(nameof(accessPolicyCode), accessPolicyCode, "Неизвестная политика доступа.");

            if (!Enum.IsDefined(interactionPolicyCode))
                throw new ArgumentOutOfRangeException(nameof(interactionPolicyCode), interactionPolicyCode, "Неизвестная политика взаимодействия.");

            if (!Enum.IsDefined(requiredAccessLevel))
                throw new ArgumentOutOfRangeException(nameof(requiredAccessLevel), requiredAccessLevel, "Неизвестный уровень доступа.");

            if (minVisitorAge <= 0)
                throw new ArgumentOutOfRangeException(nameof(minVisitorAge), minVisitorAge, "Минимальный возраст должен быть больше нуля.");

            ArgumentNullException.ThrowIfNull(openingHours);

            Id = id;
            Name = name;
            AccessPolicyCode = accessPolicyCode;
            InteractionPolicyCode = interactionPolicyCode;
            RequiredAccessLevel = requiredAccessLevel;
            MinVisitorAge = minVisitorAge;
            OpeningHours = openingHours;
            IsAvailable = isAvailable;
        }

        public int Id { get; private set; }
        public string Name { get; private set; }
        public AccessPolicy AccessPolicyCode { get; private set; }
        public InteractionPolicy InteractionPolicyCode { get; private set; }
        public AccessLevel RequiredAccessLevel { get; private set; }
        public int MinVisitorAge { get; private set; }
        public OpeningHours OpeningHours { get; private set; }
        public bool IsAvailable { get; private set; }

        public ICollection<Animal> Animals { get; private set; } = new List<Animal>();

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
}
