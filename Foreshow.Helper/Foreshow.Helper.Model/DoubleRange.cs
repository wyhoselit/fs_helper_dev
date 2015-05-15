using System;
using System.Linq;

namespace Foreshow.Helper.Model
{
    [Serializable]
    public class DoubleRange : IRange<double?>
    {
        protected bool Equals(DoubleRange other)
        {
            return Start.Equals(other.Start) && End.Equals(other.End);
        }

        public override int GetHashCode()
        {
            unchecked
            {
                return (Start.GetHashCode()*397) ^ End.GetHashCode();
            }
        }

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
        

        public double? Start { get; set; }

        public double? End { get; set; }

        public bool Includes(double? value)
        {
            if (value.HasValue)
            {
                return (!Start.HasValue || Start.Value <= value) && (!End.HasValue || value <= End.Value);
            }
            return true;
        }

        public bool Includes(IRange<double?> range)
        {
            return (!Start.HasValue || !range.Start.HasValue || Start.Value <= range.Start.Value)
                   && (
                       !End.HasValue || !range.End.HasValue ||
                       range.End <= End);
        }
        public IRange<double?> GetIntersection(IRange<double?> range1, IRange<double?> range2)
        {
            //http://stackoverflow.com/questions/7438404/how-to-get-overlap-range-of-two-range
            double? greatestStart = range1.Start > range2.Start ? range1.Start : range2.Start;
            double? smallestEnd = range1.End < range2.End ? range1.End : range2.End;

            //no intersection
            if (greatestStart > smallestEnd)
            {
                return null;
            }

            return new DoubleRange(greatestStart, smallestEnd );
        }

        public bool Overlap(IRange<double?> range1, IRange<double?> range2)
        {
            if (range2.Includes(range1.Start) || range1.Includes(range2.Start))
            {
                return true;
            }
            return false;
        }

        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != GetType()) return false;
            return Equals((DoubleRange) obj);
        }

        public override string ToString()
        {
            return String.Format("Start: {0} End: {1} : Range: {2}",
                Start,
                End,
                End - Start
                );
        }
        public static DoubleRange Range(double? start, double? end)
        {
            return new DoubleRange(start, end);
        }
        public static DoubleRange StartFrom(double start)
        {
            return new DoubleRange(start, null);
        }
        public static DoubleRange EndTo(double end)
        {
            return new DoubleRange(null, end);
        }
    }

}