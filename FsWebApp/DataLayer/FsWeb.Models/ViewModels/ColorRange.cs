using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsWeb.Models.ViewModels
{
    using Foreshow.Helper;
    using Foreshow.Helper.Model;

    public class ColorRange
    {
        public ColorRange()
        {
            
        }
        public ColorRange(double min, double max, string htmlColor)
        {
            Min = min;
            Max = max;
            HtmlColor = htmlColor;
        }
        public double? Min { get; set; }
        public double? Max { get; set; }
        public string HtmlColor { get; set; }

        public bool IsComplete()
        {
            return !HtmlColor.IsEmpty() && IsRangeComplete();
        }

        public bool IsRangeComplete()
        {
            return Min.HasValue || Max.HasValue;
        }
        public DoubleRange Range()
        {
            return DoubleRange.Range(Min,Max);
        }
    }
}
