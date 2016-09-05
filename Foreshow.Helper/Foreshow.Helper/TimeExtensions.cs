// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TimeExtensions.cs" company="">
//   
// </copyright>
// <summary>
//   Time Extensions
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using Foreshow.Helper.Model;
using Itenso.TimePeriod;
using log4net;

namespace Foreshow.Helper
{
    #region

    

    #endregion

    /// <summary>
    ///     Time Extensions
    /// </summary>
    public static class TimeExtensions
    {
        /// <summary>
        ///     The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public static bool AgeFilter(this DateTime dateTime, string age, string format = "c")
        {
            try
            {
                if (age.IsEmpty()) return true;
                TimeSpan interval;

                //Logger.DebugFormat("AgeFilter: TryTryParseExactParse:age: {0} format:{1}", age,format);
                if (TimeSpan.TryParseExact(age, format, null, out interval))
                {

                    //Logger.DebugFormat("Check Datetime: {0}(now: {1}): {2} ", DateTime.Now,dateTime, inAged);
                    var inAged = DateTime.Now.Subtract(dateTime).TotalMinutes < interval.TotalMinutes;
                   

                    return inAged;
                }
                
                Logger.WarnFormat("AgeFilter: TryParseExactParse: Problem check: {0}, age: {1}, format: {2}", 
                    dateTime, 
                    age,
                    format);
                   
                return true;
            }
            catch (Exception exp)
            {
                Logger.ErrorFormat("check: {0}, age:{1}, format{2}", dateTime, age,format);
                Logger.Error("AgeFilter: Error", exp);
                return true; 
            }
            
        }

        public static TimeSpan ToTimeSpan(this long ticks)
        {
            return TimeSpan.FromTicks(ticks);
        }

        public static long ToTicks(this TimeSpan timeSpan)
        {
            return timeSpan.Ticks;
        }

        public static DateTime ToLocalDateTime(this DateTime datetime, DateTimeKind orgTimeKind = DateTimeKind.Utc)
        {
            return DateTime.SpecifyKind(datetime, orgTimeKind).ToLocalTime();
        }

        public static DateTime UnixTimestampToDateTime(this long unixTime)
        {
            return new DateTime(1970, 1, 1, 0, 0, 0, 0).AddSeconds(unixTime);
        }

        public static DateTime UnixTimestampToDateTime(this int unixTime)
        {
            return new DateTime(1970, 1, 1, 0, 0, 0, 0).AddSeconds(unixTime);
        }

        public static DateTime UnixTimestampToDateTime(this double unixTime)
        {
            return new DateTime(1970, 1, 1, 0, 0, 0, 0).AddSeconds(unixTime);
        }

        /// <summary>
        ///     milliseconds to datetime
        /// </summary>
        /// <param name="unixTime">Milliseconds</param>
        /// <returns>Datetime</returns>
        public static DateTime UnixTimestampToDateTime(this ulong unixTime)
        {
            return new DateTime(1970, 1, 1, 0, 0, 0, 0).AddMilliseconds(unixTime);
        }

        /// <summary>
        ///     The date time to unix timestamp.
        /// </summary>
        /// <param name="dateTime">
        ///     The date time.
        /// </param>
        /// <returns>
        ///     The <see cref="double" />.
        /// </returns>
        public static double DateTimeToUnixTimestamp(this DateTime dateTime)
        {
            // http://stackoverflow.com/questions/12821998/how-to-generate-a-utc-unix-timestamp-in-c-sharp
            // create Timespan by subtracting the value provided from
            // the Unix Epoch
            var span = TimeZoneInfo.ConvertTimeToUtc(dateTime)
                       - new DateTime(1970, 1, 1, 0, 0, 0, 0);

            // return the total seconds (which is a UNIX timestamp)
            return span.TotalSeconds;
        }

        /// dt1 == {11/08/2011 17:00:00}
        /// <summary>
        ///     Rounds up div.
        ///     var dt1 = RoundUp(DateTime.Parse("2011-08-11 16:59"), TimeSpan.FromMinutes(15));
        /// </summary>
        /// <param name="dt">
        ///     DateTime
        /// </param>
        /// <param name="d">
        ///     TimeSpan
        /// </param>
        /// <returns>
        ///     RoundUp DateTime
        /// </returns>
        public static DateTime RoundUpDiv(this DateTime dt, TimeSpan d)
        {
            return new DateTime(((dt.Ticks + d.Ticks - 1)/d.Ticks)*d.Ticks);
        }

        /// <summary>
        ///     Usage: var roundedUp = date.RoundUp(TimeSpan.FromMinutes(15));
        /// </summary>
        /// <param name="dt">
        ///     DateTime
        /// </param>
        /// <param name="d">
        ///     TimeSpan
        /// </param>
        /// <returns>
        ///     RoundUp DateTime
        /// </returns>
        public static DateTime RoundUp(this DateTime dt, TimeSpan d)
        {
            // http://stackoverflow.com/questions/7029353/how-can-i-round-up-the-time-to-the-nearest-x-minutes
            var delta = (d.Ticks - (dt.Ticks%d.Ticks))%d.Ticks;
            return new DateTime(dt.Ticks + delta, dt.Kind);
        }

        /// <summary>
        ///     var roundedDown = date.RoundDown(TimeSpan.FromMinutes(15)); // 2010/02/05 10:30:00
        /// </summary>
        /// <param name="dt">
        ///     DateTime
        /// </param>
        /// <param name="d">
        ///     TimeSpan
        /// </param>
        /// <returns>
        ///     RoundUp DateTime
        /// </returns>
        public static DateTime RoundDown(this DateTime dt, TimeSpan d)
        {
            var delta = dt.Ticks%d.Ticks;
            return new DateTime(dt.Ticks - delta, dt.Kind);
        }

        /// <summary>
        ///     Rounds to nearest.
        ///     Usage: var roundedToNearest = date.RoundToNearest(TimeSpan.FromMinutes(15)); // 2010/02/05 10:30:00
        /// </summary>
        /// <param name="dt">
        ///     DateTime
        /// </param>
        /// <param name="d">
        ///     TimeSpan
        /// </param>
        /// <returns>
        ///     RoundUp DateTime
        /// </returns>
        public static DateTime RoundToNearest(this DateTime dt, TimeSpan d)
        {
            var delta = dt.Ticks%d.Ticks;
            var roundUp = delta > d.Ticks/2;

            return roundUp ? dt.RoundUp(d) : dt.RoundDown(d);
        }

        /// <summary>
        ///     The round to minute.
        /// </summary>
        /// <param name="time">
        ///     The time.
        /// </param>
        /// <returns>
        ///     The <see cref="DateTime" />.
        /// </returns>
        public static DateTime RoundToMinute(this DateTime time)
        {
            // http://stackoverflow.com/questions/1256460/determine-equality-of-datetime-values-with-minute-precision-within-linq
            return new DateTime(time.Year, time.Month, time.Day, time.Hour, time.Minute, 0, time.Kind);
        }

        /// <summary>
        ///     To the time range.
        /// </summary>
        /// <param name="dateRange">
        ///     The date range.
        /// </param>
        /// <returns>
        ///     The <see cref="TimeRange" />.
        /// </returns>
        public static TimeRange ToTimeRange(this DateRange dateRange)
        {
            if (dateRange.Start.HasValue && dateRange.End.HasValue)
            {
                return new TimeRange(dateRange.Start.Value, dateRange.End.Value);
            }

            return new TimeRange();
        }

        /// <summary>
        ///     To the time range.
        /// </summary>
        /// <param name="startTime">
        ///     The start time.
        /// </param>
        /// <param name="endTime">
        ///     The end time.
        /// </param>
        /// <returns>
        ///     The <see cref="TimeRange" />.
        /// </returns>
        public static TimeRange ToTimeRange(this DateTime startTime, DateTime endTime)
        {
            return new TimeRange(startTime, endTime);
        }

        /// <summary>
        ///     Ins the range.
        /// </summary>
        /// <param name="dateToCheck">
        ///     The date to check.
        /// </param>
        /// <param name="startDate">
        ///     The start date.
        /// </param>
        /// <param name="endDate">
        ///     The end date.
        /// </param>
        /// <returns>
        ///     The <see cref="bool" />.
        /// </returns>
        public static bool InRange(this DateTime dateToCheck, DateTime startDate, DateTime endDate)
        {
            // http://stackoverflow.com/questions/4781611/how-to-know-if-a-datetime-is-between-a-daterange-in-c-sharp
            // dateToCheck.InRange(startDate, endDate)
            return dateToCheck >= startDate && dateToCheck < endDate;
        }

        // http://msdn.microsoft.com/en-us/library/system.diagnostics.stopwatch.elapsed(v=vs.110).aspx

        /// <summary>
        ///     To the elapsed time.
        /// </summary>
        /// <param name="timeSpan">
        ///     The time span.
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string ToElapsedTime(this TimeSpan timeSpan)
        {
            return "{0:00} D:{1:00}:{2:00}:{3:00}.{4:00}".FormatString(
                timeSpan.Days,
                timeSpan.Hours,
                timeSpan.Minutes,
                timeSpan.Seconds,
                timeSpan.Milliseconds/10);
        }

        public static string ToRelativeShortString(this DateTime value, bool approximate = true)
        {
            // http://stackoverflow.com/questions/11/how-do-i-calculate-relative-time?page=1&tab=votes#tab-top
            var sb = new StringBuilder();

            var suffix = (value > DateTime.Now) ? "-" : "";

            var timeSpan = new TimeSpan(Math.Abs(DateTime.Now.Subtract(value).Ticks));

            if (timeSpan.Days > 0)
            {
                sb.AppendFormat("{0}{1}", timeSpan.Days.ToDisplayNumber("", 1000, 0), "D");
                if (approximate)
                {
                    return suffix.AddString(
                        sb,
                        (timeSpan.TotalDays % timeSpan.Days > 0) ? "+" : ""
                        );
                }
            }

            if (timeSpan.Hours > 0)
            {
                sb.AppendFormat(
                    "{0}{1}",
                    timeSpan.Hours,
                    "H");
                if (approximate)
                {
                    return suffix.AddString(
                        sb,
                        (timeSpan.TotalHours % timeSpan.Hours > 0) ? "+" : ""
                        );
                }
            }

            if (timeSpan.Minutes > 0)
            {
                sb.AppendFormat(
                    "{0}{1}",
                    timeSpan.Minutes,
                    "m");
                if (approximate)
                {
                    return suffix.AddString(
                        sb,
                        (timeSpan.TotalMinutes % timeSpan.Minutes > 0) ? "+" : ""
                        );
                }
            }

            if (timeSpan.Seconds > 0)
            {
                sb.AppendFormat(
                    "{0}{1}",
                    timeSpan.Seconds,
                    "s");
                if (approximate)
                {
                    return suffix.AddString(
                        sb,
                        (timeSpan.TotalSeconds % timeSpan.Seconds > 0) ? "+" : ""
                        );
                }
            }

            if (sb.Length == 0)
            {
                return "";
            }

            return suffix + sb;
        }

        /// <summary>
        ///     Compares a supplied date to the current date and generates a friendly English
        ///     comparison ("5 days ago", "5 days from now")
        /// </summary>
        /// <param name="value">
        ///     The value.
        /// </param>
        /// <param name="approximate">
        ///     When off, calculate timespan down to the second.
        ///     When on, approximate to the largest round unit of time.
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string ToRelativeDateString(this DateTime value, bool approximate = true)
        {
            // http://stackoverflow.com/questions/11/how-do-i-calculate-relative-time?page=1&tab=votes#tab-top
            var sb = new StringBuilder();

            var suffix = (value > DateTime.Now) ? " from now" : " ago";

            var timeSpan = new TimeSpan(Math.Abs(DateTime.Now.Subtract(value).Ticks));

            if (timeSpan.Days > 0)
            {
                sb.AppendFormat("{0} {1}", timeSpan.Days, (timeSpan.Days > 1) ? "days" : "day");
                if (approximate)
                {
                    return sb + suffix;
                }
            }

            if (timeSpan.Hours > 0)
            {
                sb.AppendFormat(
                    "{0}{1} {2}",
                    (sb.Length > 0) ? ", " : string.Empty,
                    timeSpan.Hours,
                    (timeSpan.Hours > 1) ? "hours" : "hour");
                if (approximate)
                {
                    return sb + suffix;
                }
            }

            if (timeSpan.Minutes > 0)
            {
                sb.AppendFormat(
                    "{0}{1} {2}",
                    (sb.Length > 0) ? ", " : string.Empty,
                    timeSpan.Minutes,
                    (timeSpan.Minutes > 1) ? "minutes" : "minute");
                if (approximate)
                {
                    return sb + suffix;
                }
            }

            if (timeSpan.Seconds > 0)
            {
                sb.AppendFormat(
                    "{0}{1} {2}",
                    (sb.Length > 0) ? ", " : string.Empty,
                    timeSpan.Seconds,
                    (timeSpan.Seconds > 1) ? "seconds" : "second");
                if (approximate)
                {
                    return sb + suffix;
                }
            }

            if (sb.Length == 0)
            {
                return "right now";
            }

            sb.Append(suffix);
            return sb.ToString();
        }

        /// <summary>
        ///     To the friendly display.
        /// </summary>
        /// <param name="timeSpan">
        ///     The time span.
        /// </param>
        /// <param name="maxNrOfElements">
        ///     The maximum nr of elements.
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string ToFriendlyDisplay(this TimeSpan timeSpan, int maxNrOfElements = 3)
        {
            // http://stackoverflow.com/questions/1138723/timespan-to-friendly-string-library-c
            // http://nodatime.org/
            // http://relativetime.codeplex.com

            // Example (LinqPad):
            // new TimeSpan(1,2,3,4,5).ToFriendlyDisplay(3).Dump();
            // new TimeSpan(0,5,3,4,5).ToFriendlyDisplay(3).Dump();
            // Get time span elapsed since the date.
            // TimeSpan s = DateTime.Now.Subtract(d);
            maxNrOfElements = Math.Max(Math.Min(maxNrOfElements, 5), 1);
            var parts =
                new[]
                {
                    Tuple.Create(TimeSpanElement.Day, timeSpan.Days),
                    Tuple.Create(TimeSpanElement.Hour, timeSpan.Hours),
                    Tuple.Create(TimeSpanElement.Minute, timeSpan.Minutes),
                    Tuple.Create(TimeSpanElement.Second, timeSpan.Seconds),
                    Tuple.Create(TimeSpanElement.Millisecond, timeSpan.Milliseconds)
                }.SkipWhile(i => i.Item2 <= 0)
                    .Take(maxNrOfElements);

            return string.Join(
                ", ",
                parts.Select(p => string.Format("{0} {1}{2}", p.Item2, p.Item1, p.Item2 > 1 ? "s" : string.Empty)));
        }

        /// <summary>
        ///     To the readable string.
        /// </summary>
        /// <param name="span">
        ///     The span.
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string ToReadableString(this TimeSpan span)
        {
            var formatted = string.Format(
                "{0}{1}{2}",
                (span.Days/7) > 0 ? string.Format("{0:0} weeks, ", span.Days/7) : string.Empty,
                span.Days%7 > 0 ? string.Format("{0:0} days, ", span.Days%7) : string.Empty,
                span.Hours > 0 ? string.Format("{0:0} hours, ", span.Hours) : string.Empty);

            if (formatted.EndsWith(", "))
            {
                formatted = formatted.Substring(0, formatted.Length - 2);
            }

            return formatted;
        }

        /// <summary>
        ///     Gets the readable timespan.
        /// </summary>
        /// <param name="ts">
        ///     The ts.
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string GetReadableTimespan(this TimeSpan ts)
        {
            // http://stackoverflow.com/questions/16689468/how-to-produce-human-readable-strings-to-represent-a-timespan
            // formats and its cutoffs based on totalseconds
            var cutoff = new SortedList<long, string>
            {
                {60, "{3:S}"},
                {60*60, "{2:M}, {3:S}"},
                {24*60*60, "{1:H}, {2:M}"},
                {long.MaxValue, "{0:D}, {1:H}"}
            };

            // find nearest best match
            var find = cutoff.Keys.ToList().BinarySearch((long) ts.TotalSeconds);

            // negative values indicate a nearest match
            var near = find < 0 ? Math.Abs(find) - 1 : find;

            // use custom formatter to get the string
            return string.Format(
                new HMSFormatter(),
                cutoff[cutoff.Keys[near]],
                ts.Days,
                ts.Hours,
                ts.Minutes,
                ts.Seconds);
        }

        /// <summary>
        ///     HMS Formatter
        /// </summary>
        public class HMSFormatter : ICustomFormatter, IFormatProvider
        {
            // formatter for plural/singular forms of
            // seconds/hours/days
            /// <summary>
            ///     The _plural.
            /// </summary>
            private readonly string _plural;

            /// <summary>
            ///     The _singular.
            /// </summary>
            private readonly string _singular;

            /// <summary>
            ///     Initializes a new instance of the <see cref="HMSFormatter" /> class.
            /// </summary>
            public HMSFormatter()
            {
            }

            /// <summary>
            ///     Initializes a new instance of the <see cref="HMSFormatter" /> class.
            /// </summary>
            /// <param name="plural">
            ///     The plural.
            /// </param>
            /// <param name="singular">
            ///     The singular.
            /// </param>
            private HMSFormatter(string plural, string singular)
            {
                _plural = plural;
                _singular = singular;
            }

            /// <summary>
            ///     Converts the value of a specified object to an equivalent string representation using specified format and
            ///     culture-specific formatting information.
            /// </summary>
            /// <param name="format">
            ///     A format string containing formatting specifications.
            /// </param>
            /// <param name="arg">
            ///     An object to format.
            /// </param>
            /// <param name="formatProvider">
            ///     An object that supplies format information about the current instance.
            /// </param>
            /// <returns>
            ///     The string representation of the value of <paramref name="arg" />, formatted as specified by
            ///     <paramref name="format" /> and <paramref name="formatProvider" />.
            /// </returns>
            public string Format(string format, object arg, IFormatProvider formatProvider)
            {
                if (arg != null)
                {
                    string fmt;
                    switch (format)
                    {
                        case "S": // second
                            fmt = string.Format(new HMSFormatter("{0} Seconds", "{0} Second"), "{0}", arg);
                            break;
                        case "M": // minute
                            fmt = string.Format(new HMSFormatter("{0} Minutes", "{0} Minute"), "{0}", arg);
                            break;
                        case "H": // hour
                            fmt = string.Format(new HMSFormatter("{0} Hours", "{0} Hour"), "{0}", arg);
                            break;
                        case "D": // day
                            fmt = string.Format(new HMSFormatter("{0} Days", "{0} Day"), "{0}", arg);
                            break;
                        default:

                            // plural/ singular             
                            fmt = string.Format((int) arg > 1 ? _plural : _singular, arg);

                            // watch the cast to int here...
                            break;
                    }

                    return fmt;
                }

                return string.Format(format, arg);
            }

            /// <summary>
            ///     Returns an object that provides formatting services for the specified type.
            /// </summary>
            /// <param name="formatType">
            ///     An object that specifies the type of format object to return.
            /// </param>
            /// <returns>
            ///     An instance of the object specified by <paramref name="formatType" />, if the
            ///     <see cref="T:System.IFormatProvider" /> implementation can supply that type of object; otherwise, null.
            /// </returns>
            public object GetFormat(Type formatType)
            {
                return formatType == typeof (ICustomFormatter) ? this : null;
            }
        }

        /// <summary>
        /// </summary>
        private enum TimeSpanElement
        {
            /// <summary>
            ///     The millisecond.
            /// </summary>
            Millisecond,

            /// <summary>
            ///     The second.
            /// </summary>
            Second,

            /// <summary>
            ///     The minute.
            /// </summary>
            Minute,

            /// <summary>
            ///     The hour.
            /// </summary>
            Hour,

            /// <summary>
            ///     The day.
            /// </summary>
            Day
        }
    }
}