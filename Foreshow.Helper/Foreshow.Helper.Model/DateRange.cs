using System;

namespace Foreshow.Helper.Model
{
    //http://stackoverflow.com/questions/4781611/how-to-know-if-a-datetime-is-between-a-daterange-in-c-sharp

    //[Serializable]
    //public class DateRange : IRange<DateTime>
    //{
    //    public DateRange(DateTime start, DateTime end)
    //    {
    //        Start = start;
    //        End = end;
    //    }

    //    public DateTime Start { get; private set; }

    //    public DateTime End { get; private set; }

    //    public bool Includes(DateTime value)
    //    {
    //        return (Start <= value) && (value <= End);
    //    }

    //    public bool Includes(IRange<DateTime> range)
    //    {
    //        return (Start <= range.Start) && (range.End <= End);
    //    }


    //    public IRange<DateTime> GetIntersection(IRange<DateTime> range1, IRange<DateTime> range2)
    //    {
    //        var greastestStart = range1.Start > range2.Start ? range1.Start : range2.Start;
    //        var smallestEnd = range1.End < range2.End ? range1.End : range2.End;
    //        if (greastestStart > smallestEnd)
    //        {
    //            return null;
    //        }
    //        return new DateRange(greastestStart,smallestEnd);
    //    }

    //    public bool Overlap(IRange<DateTime> range1, IRange<DateTime> range2)
    //    {
    //        if (range2.Includes(range1.Start) || range1.Includes(range2.Start))
    //        {
    //            return true;
    //        }
    //        return false;
    //    }
    //}
    [Serializable]
    public class DateRange : IRange<DateTime?>
    {
        protected bool Equals(DateRange other)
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

        public DateRange(DateTime? start, DateTime? end)
        {
            Start = start;
            End = end;
        }

        public DateTime? Start { get; private set; }

        public DateTime? End { get; private set; }

        public bool Includes(DateTime? value)
        {
            return (!Start.HasValue || Start <= value) && (!End.HasValue || value <= End);
        }

        public bool Includes(IRange<DateTime?> range)
        {
            return (!Start.HasValue || !range.Start.HasValue || Start.Value <= range.Start.Value)
                   && (
                       !End.HasValue || !range.End.HasValue ||
                       range.End <= End);
        }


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

        public bool Overlap(IRange<DateTime?> range1, IRange<DateTime?> range2)
        {
            if (range2.Includes(range1.Start) || range1.Includes(range2.Start))
            {
                return true;
            }
            return false;
        }
        public override string ToString()
        {
            return String.Format("Start: {0} End: {1} : Range: {2}",
                Start,
                End,
                End - Start
                );
        }

        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != this.GetType()) return false;
            return Equals((DateRange) obj);
        }
        public static DateRange Range(DateTime? start, DateTime? end)
        {
            return new DateRange(start,end);
        }
        public static DateRange StartFrom(DateTime start)
        {
            return new DateRange(start, null);
        }
        public static DateRange EndTo(DateTime end)
        {
            return new DateRange(null, end);
        }
    }
}