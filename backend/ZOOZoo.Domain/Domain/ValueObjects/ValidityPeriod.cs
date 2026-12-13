using System;
using System.Collections.Generic;
using System.Text;

namespace ZOOZoo.Domain.Domain.ValueObjects
{
    public sealed record ValidityPeriod
    {
        public DateTime ValidFrom { get; private set; }
        public DateTime ValidTo { get; private set; }

        public ValidityPeriod(DateTime validFrom, DateTime validTo)
        {
            if (validFrom >= validTo)
                throw new ArgumentOutOfRangeException(
                    nameof(validTo),
                    validTo,
                    "Дата окончания действия должна быть позже даты начала действия!");

            ValidFrom = validFrom;
            ValidTo = validTo;
        }

        public bool Contains(DateTime currentTime) =>
            currentTime >= ValidFrom && currentTime <= ValidTo;
    }
}
