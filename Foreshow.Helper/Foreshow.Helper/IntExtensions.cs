#region

using System;

#endregion

namespace Foreshow.Helper
{
    public static class IntExtensions
    {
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

        public static double TryGetDouble(this string val)
        {
            //http://stackoverflow.com/questions/16613224/can-i-use-a-tryparse-inside-linq-comparable
            double d;
            var success = double.TryParse(val, out d);
            return success ? d : double.MinValue;
        }


        public static long ToInt16(this string value)
        {
            Int16 result;

            var success = Int16.TryParse(value, out result);

            return success ? result : Int16.MinValue;
        }

        public static long ToInt32(this string value)
        {
            Int32 result;
            var success = Int32.TryParse(value, out result);

            return success ? result : Int32.MinValue;
        }

        public static long ToInt64(this string value)
        {
            Int64 result;
            var success = Int64.TryParse(value, out result);

            return success ? result : Int64.MinValue;
        }
    }
}