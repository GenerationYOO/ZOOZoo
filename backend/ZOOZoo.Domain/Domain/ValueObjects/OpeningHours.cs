namespace ZOOZoo.Domain.ValueObjects
{
    public sealed record OpeningHours
    {
        public TimeOnly Start { get; private set; }
        public TimeOnly End { get; private set; }

        public OpeningHours(TimeOnly start, TimeOnly end)
        {
            Start = start;
            End = end;
        }

        public bool Contains(TimeOnly time) => time.IsBetween(Start, End);
    }
}
