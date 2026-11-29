namespace ZOOZoo.Domain.Entities
{
    public class Visitor
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public DateOnly BirthDate { get; set; }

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
