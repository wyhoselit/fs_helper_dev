// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IntExtensions.cs" company="">
//   
// </copyright>
// <summary>
//   Integer Extensions
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System;
using System.Reflection;
using log4net;

namespace Foreshow.Helper
{
    #region

    

    #endregion

    /// <summary>
    ///     Integer Extensions
    /// </summary>
    public static class NumericExtensions
    {
        /// <summary>
        ///     The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        
        public static int GetTotalDigit(this int num)
        {
            //http://stackoverflow.com/questions/4483886/how-can-i-get-a-count-of-the-total-number-of-digits-in-a-number
            return (int)Math.Floor(Math.Log10(num) + 1);
        }

        // Extension method, call for any object, eg "if (x.IsNumeric())..."
        public static bool IsNumeric(this object x)
        {
            return (x != null && IsNumeric(x.GetType()));
        }

        // Method where you know the type of the object
        public static bool IsNumeric(Type type)
        {
            return IsNumeric(type, Type.GetTypeCode(type));
        }

        // Method where you know the type and the type code of the object
        public static bool IsNumeric(Type type, TypeCode typeCode)
        {
            return (typeCode == TypeCode.Decimal ||
                    (type.IsPrimitive && typeCode != TypeCode.Object && typeCode != TypeCode.Boolean &&
                     typeCode != TypeCode.Char));
        }

        /// <summary>
        ///     Nexts the double.
        /// </summary>
        /// <param name="random">
        ///     The random.
        /// </param>
        /// <param name="minValue">
        ///     The minimum value.
        /// </param>
        /// <param name="maxValue">
        ///     The maximum value.
        /// </param>
        /// <returns>
        ///     The <see cref="double" />.
        /// </returns>
        public static double NextDouble(this Random random, double minValue, double maxValue)
        {
            return random.NextDouble()*Math.Abs(maxValue - minValue) + minValue;
        }

        public static double Round(this double value, int digit = 2,
            MidpointRounding mode = MidpointRounding.AwayFromZero)
        {
            return Math.Round(value, digit, mode);
        }

        /// <summary>
        ///     Percents the specified input.
        /// </summary>
        /// <param name="input">
        ///     The input.
        /// </param>
        /// <param name="total">
        ///     The total.
        /// </param>
        /// <returns>
        ///     The <see cref="double" />.
        /// </returns>
        public static double Percent(this int input, int total, double percentBase = 100)
        {
            try
            {
                return (double) input/total*percentBase;
            }
            catch (DivideByZeroException)
            {
                return -1;
                //return double.MaxValue;
            }
            catch (Exception)
            {
                return -1;
                //return double.MinValue;
            }
        }

        public static double Percent(this double input, double total, double percentBase = 100)
        {
            try
            {
                return input/total*percentBase;
            }
            catch (DivideByZeroException)
            {
                return -1;
                //return double.MaxValue;
            }
            catch (Exception)
            {
                return -1;
                //return double.MinValue;
            }
        }

        public static double ToDouble(this int val)
        {
            if (val.IsNull()) return double.NaN;

            return val;
        }

        /// <summary>
        ///     Tries the get double.
        /// </summary>
        /// <param name="val">
        ///     The value.
        /// </param>
        /// <returns>
        ///     The <see cref="double" />.
        /// </returns>
        public static double TryGetDouble(this string val)
        {
            // http://stackoverflow.com/questions/16613224/can-i-use-a-tryparse-inside-linq-comparable
            double d;
            var success = double.TryParse(val, out d);
            return success ? d : double.MinValue;
        }

        /// <summary>
        ///     To the int16.
        /// </summary>
        /// <param name="value">
        ///     The value.
        /// </param>
        /// <returns>
        ///     The <see cref="long" />.
        /// </returns>
        public static long ToInt16(this string value)
        {
            short result;

            var success = short.TryParse(value, out result);

            return success ? result : short.MinValue;
        }

        /// <summary>
        ///     To the int32.
        /// </summary>
        /// <param name="value">
        ///     The value.
        /// </param>
        /// <returns>
        ///     The <see cref="long" />.
        /// </returns>
        public static long ToInt32(this string value)
        {
            int result;
            var success = int.TryParse(value, out result);

            return success ? result : int.MinValue;
        }

        /// <summary>
        ///     To the int64.
        /// </summary>
        /// <param name="value">
        ///     The value.
        /// </param>
        /// <returns>
        ///     The <see cref="long" />.
        /// </returns>
        public static long ToInt64(this string value)
        {
            long result;
            var success = long.TryParse(value, out result);

            return success ? result : long.MinValue;
        }
    }
}