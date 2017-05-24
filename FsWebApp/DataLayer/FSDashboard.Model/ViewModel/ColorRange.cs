using System;
using Foreshow.Helper;
using Foreshow.Helper.Model;

namespace FsDashboard.Model.ViewModel
{
    [Serializable]
    public class ColorRange
    {
        private string _htmlColor;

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

        public string HtmlColor
        {
            get { return _htmlColor; }
            set { _htmlColor = value.UrlUnescape(); }
        }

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
            return DoubleRange.Range(Min, Max);
        }
    }
}