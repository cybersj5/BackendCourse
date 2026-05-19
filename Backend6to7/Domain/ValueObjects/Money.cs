using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.ValueObjects
{
    public record Money(decimal Amount, string Currency = "RUB")
    {
        public static Money Zero => new(0m);
        public bool IsZero() => Amount == 0m;
        public Money Add(Money other)
        {
            if (Currency != other.Currency)
                throw new InvalidOperationException($"Currency mismatch: {Currency} vs {other.Currency}");
            return new Money(Amount + other.Amount, Currency);
        }

        public Money Multiply(decimal factor) =>
            new(Amount * factor, Currency);
    }
}
