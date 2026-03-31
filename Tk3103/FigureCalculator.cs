using System;

namespace Tk3103
{
    public static class FigureCalculator
    {
        public static double Calculate(string figure, double[] values)
        {
            switch (figure)
            {
                case "Треугольник": return values.Length >= 3 ? values[0] + values[1] + values[2] : 0;
                case "Круг": return values.Length >= 1 ? 2 * Math.PI * values[0] : 0;
                case "Прямоугольник": return values.Length >= 2 ? 2 * (values[0] + values[1]) : 0;
                default: return 0;
            };
        }

        public static bool ValidateValues(double[] values)
        {
            foreach (var v in values)
                if (v <= 0) return false;
            return true;
        }
    }
}