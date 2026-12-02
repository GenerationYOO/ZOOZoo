namespace ZOOZoo.Domain.Entities
{
    public class Visitor
    {
        private Visitor()
        {
            Name = null!;
        }

        public Visitor(int id, string name, DateOnly birthDate)
        {
            if (id < 0)
                throw new ArgumentOutOfRangeException(nameof(id), id, "ID не может быть отрицательным.");

            ArgumentException.ThrowIfNullOrWhiteSpace(name);

            if (birthDate > DateOnly.FromDateTime(DateTime.Today))
                throw new ArgumentOutOfRangeException(nameof(birthDate), birthDate,
                    "Дата рождения не может быть в будущем.");

            Id = id;
            Name = name;
            BirthDate = birthDate;
        }

        public int Id { get; private set; }
        public string Name { get; private set; }
        public DateOnly BirthDate { get; private set; }

        public int GetAgeAt(DateOnly date)
        {
            var birthDate = BirthDate;
            if (date < birthDate)
                throw new ArgumentOutOfRangeException(nameof(date), date,
                    "Дата проверки не может предшествовать дате рождения.");

            var age = date.Year - birthDate.Year;
            // Для родившихся 29 февраля AddYears использует 28 февраля в невисокосном году.
            return birthDate.AddYears(age) > date ? age - 1 : age;
        }
    }
}
