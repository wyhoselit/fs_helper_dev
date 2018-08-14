using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace StandardUnits
{
    /// <summary>
    /// This class handles Customer Generated Calculations.
    /// </summary>
    public class SpecialCalculations
    {

        /// <summary>
        /// Example...
        /// Returns the Sum of the specified numbers.
        /// </summary>
        /// <param name="Value1"></param>
        /// <param name="Value2"></param>
        /// <param name="Result"></param>
        [Description("Returns the Sum of the specified numbers."), Category("Simple Math Functions")]
        public static void Add(double Value1, double Value2, out double Result)
        {
            Result = Value1 + Value2;
        }

    }

}