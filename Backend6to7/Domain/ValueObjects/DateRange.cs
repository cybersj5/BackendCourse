using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.ValueObjects
{
    public record DateRange(DateOnly Start, DateOnly End)
    {
        public int Days => End.DayNumber - Start.DayNumber + 1;
        public bool IsValid() => Start <= End;

        public bool OverlapsWith(DateRange other) =>
            Start <= other.End && other.Start <= End;
    }
}
