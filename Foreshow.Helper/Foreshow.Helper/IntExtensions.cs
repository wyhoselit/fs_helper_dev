#region

using System;
using System.Reflection;
using log4net;

#endregion

namespace Foreshow.Helper
{
    /// <summary>
    ///     Integer Extensions
    /// </summary>
    public static class IntExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        ///     Nexts the double.
        /// </summary>
        /// <param name="random">The random.</param>
        /// <param name="minValue">The minimum value.</param>
        /// <param name="maxValue">The maximum value.</param>
        /// <returns></returns>
        public static double NextDouble(this Random random,
            double minValue,
            double maxValue)
        {
            return random.NextDouble()*(Math.Abs(maxValue - minValue)) + minValue;
        }

        /// <summary>
        ///     Percents the specified input.
        /// </summary>
        /// <param name="input">The input.</param>
        /// <param name="total">The total.</param>
        /// <returns></returns>
        public static double Percent(this int input, int total)
        {
            try
            {
                return (double) (input)/total;
            }
            catch (DivideByZeroException)
            {
                return double.MaxValue;
            }
            catch (Exception)
            {
                return double.MinValue;
            }
        }

        /// <summary>
        ///     Tries the get double.
        /// </summary>
        /// <param name="val">The value.</param>
        /// <returns></returns>
        public static double TryGetDouble(this string val)
        {
            //http://stackoverflow.com/questions/16613224/can-i-use-a-tryparse-inside-linq-comparable
            double d;
            var success = double.TryParse(val, out d);
            return success ? d : double.MinValue;
        }


        /// <summary>
        ///     To the int16.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns></returns>
        public static long ToInt16(this string value)
        {
            Int16 result;

            var success = Int16.TryParse(value, out result);

            return success ? result : Int16.MinValue;
        }

        /// <summary>
        ///     To the int32.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns></returns>
        public static long ToInt32(this string value)
        {
            Int32 result;
            var success = Int32.TryParse(value, out result);

            return success ? result : Int32.MinValue;
        }

        /// <summary>
        ///     To the int64.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns></returns>
        public static long ToInt64(this string value)
        {
            Int64 result;
            var success = Int64.TryParse(value, out result);

            return success ? result : Int64.MinValue;
        }
    }
}