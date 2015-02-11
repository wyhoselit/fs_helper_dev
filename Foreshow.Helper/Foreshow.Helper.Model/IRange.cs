using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Foreshow.Helper.Model
{
    public interface IRange<T>
    {
        T Start { get; }

        T End { get; }

        bool Includes(T value);

        bool Includes(IRange<T> range);

        IRange<T> GetIntersection(IRange<T> range1, IRange<T> range2);

        bool Overlap(IRange<T> range1, IRange<T> range2);
    }

}
