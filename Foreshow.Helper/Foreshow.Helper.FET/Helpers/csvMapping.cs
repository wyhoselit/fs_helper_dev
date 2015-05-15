#region

using System;
using System.Globalization;
using CsvHelper.TypeConversion;

#endregion

namespace Foreshow.Helper.FET.Helpers
{
    public class DateTimeNullToCurrentConverter : DefaultTypeConverter
    {
        public override object ConvertFromString(TypeConverterOptions options, string text)
        {
            try
            {
                //                http://stackoverflow.com/questions/3373295/converting-a-custom-date-format-string-to-a-datetime
                //                Time Format Strings
                //                https://msdn.microsoft.com/en-us/library/8kb3ddd4.aspx
                var dt = DateTime.Now;
                if (text.IsNotNull())
                {
                    dt = DateTime.Parse(text);
                }

                return dt;
            }
            catch (Exception)
            {
                return DateTime.Now;
            }
        }

        public override bool CanConvertFrom(Type type)
        {
            return type == typeof (string);
        }
    }

    public class DateTimeISO8601Converter : DefaultTypeConverter
    {
        public override object ConvertFromString(TypeConverterOptions options, string text)
        {
            try
            {
//                http://stackoverflow.com/questions/3373295/converting-a-custom-date-format-string-to-a-datetime
//                Time Format Strings
//                https://msdn.microsoft.com/en-us/library/8kb3ddd4.aspx
                var dt = DateTime.ParseExact(text,
                    @"yyyy-MM-dd HH:mm:ss,fff",
                    CultureInfo.InvariantCulture);
                return dt;
            }
            catch (Exception)
            {
                return DateTime.Now;
            }
        }

        public override bool CanConvertFrom(Type type)
        {
            return type == typeof (string);
        }
    }

    public class MyDoubleConverter : DefaultTypeConverter
    {
        public override object ConvertFromString(TypeConverterOptions options, string text)
        {
            double d;
            var success = double.TryParse(text, out d);
            return success ? d : -1;
        }

        public override bool CanConvertFrom(Type type)
        {
            return type == typeof (string);
        }
    }

    public class GroupIdConverter : DefaultTypeConverter
    {
        public override object ConvertFromString(TypeConverterOptions options, string text)
        {
            if (text.IsNull()) return base.ConvertFromString(options, null);

            return text.GetFileName("~");
        }

        public override bool CanConvertFrom(Type type)
        {
            return type == typeof (string);
        }
    }
}