using Domain.Enums;
using Domain.ValueObjects;

namespace Domain.Entities
{
    public class Scooter
    {
        public Guid Id { get; private set; }
        public string ModelName { get; private set; } = null!;
        public string SerialNumber { get; private set; } = null!;
        public ScooterCategory Category { get; private set; }
        public Money DailyRate { get; private set; } = null!;
        public Money Deposit { get; private set; } = null!;
        public ScooterCondition Condition { get; private set; }

        // EF Core требует конструктор без параметров
        private Scooter() { }

        public static Scooter Create(string modelName, string serialNumber,
            ScooterCategory category, Money dailyRate, Money deposit,
            ScooterCondition condition)
        {
            return new Scooter
            {
                Id = Guid.NewGuid(),
                ModelName = modelName,
                SerialNumber = serialNumber,
                Category = category,
                DailyRate = dailyRate,
                Deposit = deposit,
                Condition = condition
            };
        }
    }
}
