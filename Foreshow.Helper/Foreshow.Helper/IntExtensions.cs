// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IntExtensions.cs" company="">
//   
// </copyright>
// <summary>
//   Integer Extensions
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper
{
    #region

    using System;
    using System.Drawing;
    using System.Reflection;

    using log4net;

    #endregion

    /// <summary>
    ///     Integer Extensions
    /// </summary>
    public static class IntExtensions
    {
        /// <summary>
        ///     The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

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
            return (typeCode == TypeCode.Decimal || (type.IsPrimitive && typeCode != TypeCode.Object && typeCode != TypeCode.Boolean && typeCode != TypeCode.Char));
        }


        public static string GetBlendedColor(this double currentValue,
            double highest,
            string low,
            string middle,
            string high)
        {
            return currentValue.Percent(highest).GetBlendedColor(low, middle, high);
        }

        public static string GetBlendedColor(this double percentage, string low, string middle, string high)
        {
            //http://stackoverflow.com/questions/6394304/algorithm-how-do-i-fade-from-red-to-green-via-yellow-using-rgb-values
            Color lowColor = Color.FromName(low);
            Color middleColor = Color.FromName(middle);
            Color highColor = Color.FromName(high);
            if (percentage < 50)
            {
                return lowColor.Interpolate(middleColor, percentage / 50.0).Name;
            }
            return middleColor.Interpolate(highColor, (percentage - 50) / 50.0).Name;
        }

        public static string GetBlendedColor(this double currentValue,
            double highest,
            string low,
            string high)
        {
            return currentValue.Percent(highest).GetBlendedColor(low, high);
        }

        public static string GetBlendedColor(this double percentage, string low, string high)
        {
            //http://stackoverflow.com/questions/6394304/algorithm-how-do-i-fade-from-red-to-green-via-yellow-using-rgb-values
            Color lowColor = Color.FromName(low);
            Color highColor = Color.FromName(high);

            return lowColor.Interpolate(highColor, percentage / 100.0 ).Name;
        }

        public static Color Interpolate(this Color source, Color target, double percentToOne)
        {
            var r = (byte)(source.R + (target.R - source.R) * percentToOne);
            var g = (byte)(source.G + (target.G - source.G) * percentToOne);
            var b = (byte)(source.B + (target.B - source.B) * percentToOne);
            return Color.FromArgb(255, r, g, b);
        }


        /// <summary>
        /// Nexts the double.
        /// </summary>
        /// <param name="random">
        /// The random.
        /// </param>
        /// <param name="minValue">
        /// The minimum value.
        /// </param>
        /// <param name="maxValue">
        /// The maximum value.
        /// </param>
        /// <returns>
        /// The <see cref="double"/>.
        /// </returns>
        public static double NextDouble(this Random random, double minValue, double maxValue)
        {
            return random.NextDouble() * Math.Abs(maxValue - minValue) + minValue;
        }



        /// <summary>
        /// Percents the specified input.
        /// </summary>
        /// <param name="input">
        /// The input.
        /// </param>
        /// <param name="total">
        /// The total.
        /// </param>
        /// <returns>
        /// The <see cref="double"/>.
        /// </returns>
        public static double Percent(this int input, int total,double percentBase=100)
        {
            try
            {
                return (double)input / total * percentBase;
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
                return input / total * percentBase;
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
            if(val.IsNull()) return Double.NaN;

            return val;
        }

        /// <summary>
        /// Tries the get double.
        /// </summary>
        /// <param name="val">
        /// The value.
        /// </param>
        /// <returns>
        /// The <see cref="double"/>.
        /// </returns>
        public static double TryGetDouble(this string val)
        {
            // http://stackoverflow.com/questions/16613224/can-i-use-a-tryparse-inside-linq-comparable
            double d;
            var success = double.TryParse(val, out d);
            return success ? d : double.MinValue;
        }

        /// <summary>
        /// To the int16.
        /// </summary>
        /// <param name="value">
        /// The value.
        /// </param>
        /// <returns>
        /// The <see cref="long"/>.
        /// </returns>
        public static long ToInt16(this string value)
        {
            short result;

            var success = short.TryParse(value, out result);

            return success ? result : short.MinValue;
        }

        /// <summary>
        /// To the int32.
        /// </summary>
        /// <param name="value">
        /// The value.
        /// </param>
        /// <returns>
        /// The <see cref="long"/>.
        /// </returns>
        public static long ToInt32(this string value)
        {
            int result;
            var success = int.TryParse(value, out result);

            return success ? result : int.MinValue;
        }

        /// <summary>
        /// To the int64.
        /// </summary>
        /// <param name="value">
        /// The value.
        /// </param>
        /// <returns>
        /// The <see cref="long"/>.
        /// </returns>
        public static long ToInt64(this string value)
        {
            long result;
            var success = long.TryParse(value, out result);

            return success ? result : long.MinValue;
        }
    }
}