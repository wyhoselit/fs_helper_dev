// --------------------------------------------------------------------------------------------------------------------
// <copyright file="csvMapping.cs" company="">
//   
// </copyright>
// <summary>
//   The date time null to current converter.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.FET.Helpers
{
    #region

    using System;
    using System.Globalization;

    using CsvHelper.TypeConversion;

    #endregion

    /// <summary>
    /// The date time null to current converter.
    /// </summary>
    public class DateTimeNullToCurrentConverter : DefaultTypeConverter
    {
        /// <summary>
        /// The convert from string.
        /// </summary>
        /// <param name="options">
        /// The options.
        /// </param>
        /// <param name="text">
        /// The text.
        /// </param>
        /// <returns>
        /// The <see cref="object"/>.
        /// </returns>
        public override object ConvertFromString(TypeConverterOptions options, string text)
        {
            try
            {
                // http://stackoverflow.com/questions/3373295/converting-a-custom-date-format-string-to-a-datetime
                // Time Format Strings
                // https://msdn.microsoft.com/en-us/library/8kb3ddd4.aspx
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

        /// <summary>
        /// The can convert from.
        /// </summary>
        /// <param name="type">
        /// The type.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public override bool CanConvertFrom(Type type)
        {
            return type == typeof(string);
        }
    }

    /// <summary>
    /// The date time is o 8601 converter.
    /// </summary>
    public class DateTimeISO8601Converter : DefaultTypeConverter
    {
        /// <summary>
        /// The convert from string.
        /// </summary>
        /// <param name="options">
        /// The options.
        /// </param>
        /// <param name="text">
        /// The text.
        /// </param>
        /// <returns>
        /// The <see cref="object"/>.
        /// </returns>
        public override object ConvertFromString(TypeConverterOptions options, string text)
        {
            try
            {
                // http://stackoverflow.com/questions/3373295/converting-a-custom-date-format-string-to-a-datetime
                // Time Format Strings
                // https://msdn.microsoft.com/en-us/library/8kb3ddd4.aspx
                var dt = DateTime.ParseExact(text, @"yyyy-MM-dd HH:mm:ss,fff", CultureInfo.InvariantCulture);
                return dt;
            }
            catch (Exception)
            {
                return DateTime.Now;
            }
        }

        /// <summary>
        /// The can convert from.
        /// </summary>
        /// <param name="type">
        /// The type.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public override bool CanConvertFrom(Type type)
        {
            return type == typeof(string);
        }
    }

    /// <summary>
    /// The my double converter.
    /// </summary>
    public class MyDoubleConverter : DefaultTypeConverter
    {
        /// <summary>
        /// The convert from string.
        /// </summary>
        /// <param name="options">
        /// The options.
        /// </param>
        /// <param name="text">
        /// The text.
        /// </param>
        /// <returns>
        /// The <see cref="object"/>.
        /// </returns>
        public override object ConvertFromString(TypeConverterOptions options, string text)
        {
            double d;
            var success = double.TryParse(text, out d);
            return success ? d : -1;
        }

        /// <summary>
        /// The can convert from.
        /// </summary>
        /// <param name="type">
        /// The type.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public override bool CanConvertFrom(Type type)
        {
            return type == typeof(string);
        }
    }

    /// <summary>
    /// The group id converter.
    /// </summary>
    public class GroupIdConverter : DefaultTypeConverter
    {
        /// <summary>
        /// The convert from string.
        /// </summary>
        /// <param name="options">
        /// The options.
        /// </param>
        /// <param name="text">
        /// The text.
        /// </param>
        /// <returns>
        /// The <see cref="object"/>.
        /// </returns>
        public override object ConvertFromString(TypeConverterOptions options, string text)
        {
            if (text.IsNull())
            {
                return base.ConvertFromString(options, null);
            }

            return text.GetFileName("~");
        }

        /// <summary>
        /// The can convert from.
        /// </summary>
        /// <param name="type">
        /// The type.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public override bool CanConvertFrom(Type type)
        {
            return type == typeof(string);
        }
    }
}