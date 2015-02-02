using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Foreshow.Helper.Model;
using Itenso.TimePeriod;

namespace Foreshow.Helper
{
    public static class TimeExtensions
    {
        public static TimeRange ToTimeRange(this DateRange dateRange)
        {
            return new TimeRange(dateRange.Start, dateRange.End);
        }

        public static TimeRange ToTimeRange(this DateTime startTime, DateTime endTime)
        {
            return new TimeRange(startTime, endTime);
        }

        // http://stackoverflow.com/questions/4781611/how-to-know-if-a-datetime-is-between-a-daterange-in-c-sharp
        //dateToCheck.InRange(startDate, endDate)
        public static bool InRange(this DateTime dateToCheck, DateTime startDate, DateTime endDate)
        {
            return dateToCheck >= startDate && dateToCheck < endDate;
        }

        //http://msdn.microsoft.com/en-us/library/system.diagnostics.stopwatch.elapsed(v=vs.110).aspx

        public static string ToElapsedTime(this TimeSpan timeSpan)
        {
            return "{0:00} D:{1:00}:{2:00}:{3:00}.{4:00}".FormatString(
                timeSpan.Days,
                timeSpan.Hours,
                timeSpan.Minutes,
                timeSpan.Seconds,
                timeSpan.Milliseconds/10
                );
        }

        //http://stackoverflow.com/questions/11/how-do-i-calculate-relative-time?page=1&tab=votes#tab-top
        /// <summary>
        ///     Compares a supplied date to the current date and generates a friendly English
        ///     comparison ("5 days ago", "5 days from now")
        /// </summary>
        /// <param name="date">The date to convert</param>
        /// <param name="approximate">
        ///     When off, calculate timespan down to the second.
        ///     When on, approximate to the largest round unit of time.
        /// </param>
        /// <returns></returns>
        public static string ToRelativeDateString(this DateTime value, bool approximate)
        {
            var sb = new StringBuilder();

            string suffix = (value > DateTime.Now) ? " from now" : " ago";

            var timeSpan = new TimeSpan(Math.Abs(DateTime.Now.Subtract(value).Ticks));

            if (timeSpan.Days > 0)
            {
                sb.AppendFormat("{0} {1}", timeSpan.Days,
                    (timeSpan.Days > 1) ? "days" : "day");
                if (approximate) return sb + suffix;
            }
            if (timeSpan.Hours > 0)
            {
                sb.AppendFormat("{0}{1} {2}", (sb.Length > 0) ? ", " : string.Empty,
                    timeSpan.Hours, (timeSpan.Hours > 1) ? "hours" : "hour");
                if (approximate) return sb + suffix;
            }
            if (timeSpan.Minutes > 0)
            {
                sb.AppendFormat("{0}{1} {2}", (sb.Length > 0) ? ", " : string.Empty,
                    timeSpan.Minutes, (timeSpan.Minutes > 1) ? "minutes" : "minute");
                if (approximate) return sb + suffix;
            }
            if (timeSpan.Seconds > 0)
            {
                sb.AppendFormat("{0}{1} {2}", (sb.Length > 0) ? ", " : string.Empty,
                    timeSpan.Seconds, (timeSpan.Seconds > 1) ? "seconds" : "second");
                if (approximate) return sb + suffix;
            }
            if (sb.Length == 0) return "right now";

            sb.Append(suffix);
            return sb.ToString();
        }

        //http://nodatime.org/
        //http://relativetime.codeplex.com

        //        Example (LinqPad):
        //new TimeSpan(1,2,3,4,5).ToFriendlyDisplay(3).Dump();
        //new TimeSpan(0,5,3,4,5).ToFriendlyDisplay(3).Dump();
        // Get time span elapsed since the date.
        // TimeSpan s = DateTime.Now.Subtract(d);
        //http://stackoverflow.com/questions/1138723/timespan-to-friendly-string-library-c
        //
        public static string ToFriendlyDisplay(this TimeSpan timeSpan, int maxNrOfElements = 3)
        {
            maxNrOfElements = Math.Max(Math.Min(maxNrOfElements, 5), 1);
            IEnumerable<Tuple<TimeSpanElement, int>> parts = new[]
            {
                Tuple.Create(TimeSpanElement.Day, timeSpan.Days),
                Tuple.Create(TimeSpanElement.Hour, timeSpan.Hours),
                Tuple.Create(TimeSpanElement.Minute, timeSpan.Minutes),
                Tuple.Create(TimeSpanElement.Second, timeSpan.Seconds),
                Tuple.Create(TimeSpanElement.Millisecond, timeSpan.Milliseconds)
            }
                .SkipWhile(i => i.Item2 <= 0)
                .Take(maxNrOfElements);

            return string.Join(", ",
                parts.Select(p => string.Format("{0} {1}{2}", p.Item2, p.Item1, p.Item2 > 1 ? "s" : string.Empty)));
        }

        public static string ToReadableString(this TimeSpan span)
        {
            string formatted = string.Format("{0}{1}{2}",
                (span.Days/7) > 0 ? string.Format("{0:0} weeks, ", span.Days/7) : string.Empty,
                span.Days%7 > 0 ? string.Format("{0:0} days, ", span.Days%7) : string.Empty,
                span.Hours > 0 ? string.Format("{0:0} hours, ", span.Hours) : string.Empty);

            if (formatted.EndsWith(", ")) formatted = formatted.Substring(0, formatted.Length - 2);

            return formatted;
        }

        private enum TimeSpanElement
        {
            Millisecond,
            Second,
            Minute,
            Hour,
            Day
        }
    }
}