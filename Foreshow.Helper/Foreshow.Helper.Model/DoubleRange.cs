// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DoubleRange.cs" company="">
//   
// </copyright>
// <summary>
//   The double range.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Model
{
    #region

    using System;

    #endregion

    /// <summary>
    ///     The double range.
    /// </summary>
    [Serializable]
    public class DoubleRange : IRange<double?>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DoubleRange"/> class.
        /// </summary>
        /// <param name="start">
        /// The start.
        /// </param>
        /// <param name="end">
        /// The end.
        /// </param>
        public DoubleRange(double? start, double? end)
        {
            if (start > end)
            {
                Start = end;
                End = start;
            }
            else
            {
                Start = start;
                End = end;
            }
        }

        /// <summary>
        ///     Gets or sets the start.
        /// </summary>
        public double? Start { get; set; }

        /// <summary>
        ///     Gets or sets the end.
        /// </summary>
        public double? End { get; set; }

        /// <summary>
        /// The includes.
        /// </summary>
        /// <param name="value">
        /// The value.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public bool Includes(double? value)
        {
            if (value.HasValue)
            {
                return (!Start.HasValue || Start.Value <= value) && (!End.HasValue || value <= End.Value);
            }

            return true;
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
        public bool Includes(IRange<double?> range)
        {
            return (!Start.HasValue || !range.Start.HasValue || Start.Value <= range.Start.Value)
                   && (!End.HasValue || !range.End.HasValue || range.End <= End);
        }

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
        public IRange<double?> GetIntersection(IRange<double?> range1, IRange<double?> range2)
        {
            // http://stackoverflow.com/questions/7438404/how-to-get-overlap-range-of-two-range
            var greatestStart = range1.Start > range2.Start ? range1.Start : range2.Start;
            var smallestEnd = range1.End < range2.End ? range1.End : range2.End;

            // no intersection
            if (greatestStart > smallestEnd)
            {
                return null;
            }

            return new DoubleRange(greatestStart, smallestEnd);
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
        public bool Overlap(IRange<double?> range1, IRange<double?> range2)
        {
            if (range2.Includes(range1.Start) || range1.Includes(range2.Start))
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// The equals.
        /// </summary>
        /// <param name="other">
        /// The other.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        protected bool Equals(DoubleRange other)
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

            if (obj.GetType() != GetType())
            {
                return false;
            }

            return Equals((DoubleRange)obj);
        }

        /// <summary>
        ///     The to string.
        /// </summary>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public override string ToString()
        {
            return string.Format("Start: {0} End: {1} : Range: {2}", Start, End, End - Start);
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
        /// The <see cref="DoubleRange"/>.
        /// </returns>
        public static DoubleRange Range(double? start, double? end)
        {
            return new DoubleRange(start, end);
        }

        /// <summary>
        /// The start from.
        /// </summary>
        /// <param name="start">
        /// The start.
        /// </param>
        /// <returns>
        /// The <see cref="DoubleRange"/>.
        /// </returns>
        public static DoubleRange StartFrom(double start)
        {
            return new DoubleRange(start, null);
        }

        /// <summary>
        /// The end to.
        /// </summary>
        /// <param name="end">
        /// The end.
        /// </param>
        /// <returns>
        /// The <see cref="DoubleRange"/>.
        /// </returns>
        public static DoubleRange EndTo(double end)
        {
            return new DoubleRange(null, end);
        }
    }
}