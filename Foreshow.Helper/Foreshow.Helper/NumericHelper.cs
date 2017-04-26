using System;

namespace Foreshow.Helper
{
    public class NumericHelper
    {
        public static double GetRandomNumber(double min, double max)
        {
            var random = new Random();
            return random.NextDouble(min, max);
        }
    }
}