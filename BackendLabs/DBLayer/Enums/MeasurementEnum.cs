using System;
using System.Collections.Generic;
using System.Text;

namespace DBLayer.Enums
{
    public enum MeasurementEnum : int
    {
        Grams = 1,        // "г"
        Pieces = 2,       // "шт"
        Milliliters = 3   // "мл"
    }

    public static class MeasurementEnumExtensions
    {
        public static string GetLabel(this MeasurementEnum measurement) => measurement switch
        {
            MeasurementEnum.Grams => "г",
            MeasurementEnum.Pieces => "шт",
            MeasurementEnum.Milliliters => "мл",
            _ => throw new ArgumentOutOfRangeException(nameof(measurement), measurement, null)
        };
    }
}
