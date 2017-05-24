// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DateRange.cs" company="">
//   
// </copyright>
// <summary>
//   The date range.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Model
{
    #region

    using System;

    #endregion

    // http://stackoverflow.com/questions/4781611/how-to-know-if-a-datetime-is-between-a-daterange-in-c-sharp

    // [Serializable]
    // public class DateRange : IRange<DateTime>
    // {
    // public DateRange(DateTime start, DateTime end)
    // {
    // Start = start;
    // End = end;
    // }

    // public DateTime Start { get; private set; }

    // public DateTime End { get; private set; }

    // public bool Includes(DateTime value)
    // {
    // return (Start <= value) && (value <= End);
    // }

    // public bool Includes(IRange<DateTime> range)
    // {
    // return (Start <= range.Start) && (range.End <= End);
    // }

    // public IRange<DateTime> GetIntersection(IRange<DateTime> range1, IRange<DateTime> range2)
    // {
    // var greastestStart = range1.Start > range2.Start ? range1.Start : range2.Start;
    // var smallestEnd = range1.End < range2.End ? range1.End : range2.End;
    // if (greastestStart > smallestEnd)
    // {
    // return null;
    // }
    // return new DateRange(greastestStart,smallestEnd);
    // }

    // public bool Overlap(IRange<DateTime> range1, IRange<DateTime> range2)
    // {
    // if (range2.Includes(range1.Start) || range1.Includes(range2.Start))
    // {
    // return true;
    // }
    // return false;
    // }
    // }
    /// <summary>
    ///     The date range.
    /// </summary>
    [Serializable]
    public class DateRange : IRange<DateTime?>
    {
        public DateRange()
        {
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="DateRange"/> class.
        /// </summary>
        /// <param name="start">
        /// The start.
        /// </param>
        /// <param name="end">
        /// The end.
        /// </param>
        public DateRange(DateTime? start, DateTime? end)
        {
            Start = start;
            End = end;
        }

        /// <summary>
        ///     Gets the start.
        /// </summary>
        public DateTime? Start { get; set; }

        /// <summary>
        ///     Gets the end.
        /// </summary>
        public DateTime? End { get; set; }

        /// <summary>
        /// The includes.
        /// </summary>
        /// <param name="value">
        /// The value.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public bool Includes(DateTime? value)
        {
            return (!Start.HasValue || Start <= value) && (!End.HasValue || value <= End);
        }

        /// <summary>
        /// The includes.
        /// </summary>
        /// <param name="range">
        /// The range.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public bool Includes(IRange<DateTime?> range)
        {
            return (!Start.HasValue || !range.Start.HasValue || Start.Value <= range.Start.Value)
                   && (!End.HasValue || !range.End.HasValue || range.End <= End);
        }

        public TimeSpan RangeTimeSpan => (End - Start) ?? TimeSpan.MaxValue;
        
        /// <summary>
        /// The get intersection.
        /// </summary>
        /// <param name="range1">
        /// The range 1.
        /// </param>
        /// <param name="range2">
        /// The range 2.
        /// </param>
        /// <returns>
        /// The <see cref="IRange"/>.
        /// </returns>
        public IRange<DateTime?> GetIntersection(IRange<DateTime?> range1, IRange<DateTime?> range2)
        {
            var greastestStart = range1.Start > range2.Start ? range1.Start : range2.Start;
            var smallestEnd = range1.End < range2.End ? range1.End : range2.End;
            if (greastestStart > smallestEnd)
            {
                return null;
            }

            return new DateRange(greastestStart, smallestEnd);
        }

        /// <summary>
        /// The overlap.
        /// </summary>
        /// <param name="range1">
        /// The range 1.
        /// </param>
        /// <param name="range2">
        /// The range 2.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public bool Overlap(IRange<DateTime?> range1, IRange<DateTime?> range2)
        {
            if (range2.Includes(range1.Start) || range1.Includes(range2.Start))
            {
                return true;
            }

            return false;
        }


        //public TimeSpan Range = End - Start;
        /// <summary>
        /// The equals.
        /// </summary>
        /// <param name="other">
        /// The other.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        protected bool Equals(DateRange other)
        {
            return Start.Equals(other.Start) && End.Equals(other.End);
        }

        /// <summary>
        ///     The get hash code.
        /// </summary>
        /// <returns>
        ///     The <see cref="int" />.
        /// </returns>
        public override int GetHashCode()
        {
            unchecked
            {
                return (Start.GetHashCode() * 397) ^ End.GetHashCode();
            }
        }

        /// <summary>
        ///     The to string.
        /// </summary>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public override string ToString()
        {
            var range = End - Start;

            if( range.HasValue && range.Value.TotalDays >= 1)
            {

                return $"{Start?.ToString("yyyy/MM/dd HH:mm:ss")} ~" +
                       $" {End?.ToString("MM/dd HH:mm:ss")}" +
                       $"[{range}]"; //, Start, End, End - Start);
            }
            return $"{Start?.ToString("yyyy/MM/dd HH:mm:ss")} ~" +
                       $" {End?.ToString("HH:mm:ss")}" +
                       (range.HasValue ? $"[{range}]" : "");
        }

        /// <summary>
        /// The equals.
        /// </summary>
        /// <param name="obj">
        /// The obj.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj))
            {
                return false;
            }

            if (ReferenceEquals(this, obj))
            {
                return true;
            }

            if (obj.GetType() != this.GetType())
            {
                return false;
            }

            return Equals((DateRange)obj);
        }

        /// <summary>
        /// The range.
        /// </summary>
        /// <param name="start">
        /// The start.
        /// </param>
        /// <param name="end">
        /// The end.
        /// </param>
        /// <returns>
        /// The <see cref="DateRange"/>.
        /// </returns>
        public static DateRange Range(DateTime? start, DateTime? end)
        {
            return new DateRange(start, end);
        }

        /// <summary>
        /// The start from.
        /// </summary>
        /// <param name="start">
        /// The start.
        /// </param>
        /// <returns>
        /// The <see cref="DateRange"/>.
        /// </returns>
        public static DateRange StartFrom(DateTime start)
        {
            return new DateRange(start, null);
        }

        /// <summary>
        /// The end to.
        /// </summary>
        /// <param name="end">
        /// The end.
        /// </param>
        /// <returns>
        /// The <see cref="DateRange"/>.
        /// </returns>
        public static DateRange EndTo(DateTime end)
        {
            return new DateRange(null, end);
        }
    }
}