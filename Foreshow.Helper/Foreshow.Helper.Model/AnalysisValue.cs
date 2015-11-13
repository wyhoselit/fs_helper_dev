using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Foreshow.Helper.Model
{

    /// <summary>
    /// The analysis.
    /// </summary>
    public class AnalysisValue
    {
        /// <summary>
        /// The complete case.
        /// </summary>
        public uint CompleteCase;

        /// <summary>
        /// The count.
        /// </summary>
        public uint SampleCount;

        /// <summary>
        /// Gets or sets the min.
        /// </summary>
        public double Min { get; set; }

        /// <summary>
        /// Gets or sets the max.
        /// </summary>
        public double Max { get; set; }

        /// <summary>
        /// Gets or sets the avg.
        /// </summary>
        public double Avg { get; set; }

        /// <summary>
        /// Gets the range.
        /// </summary>
        public double Range
        {
            get
            {
                return Max - Min;
            }
        }

        /// <summary>
        /// Gets or sets the sum.
        /// </summary>
        public double Sum { get; set; }

        /// <summary>
        /// Gets or sets the mean.
        /// </summary>
        public double Mean { get; set; }

        /// <summary>
        /// Gets or sets the standard deviation.
        /// </summary>
        public double StandardDeviation { get; set; }

        /// <summary>
        /// Gets or sets the median.
        /// </summary>
        public double Median { get; set; }

        /// <summary>
        /// Gets or sets the first quartile.
        /// </summary>
        public double FirstQuartile { get; set; }

        /// <summary>
        /// Gets or sets the third quartile.
        /// </summary>
        public double ThirdQuartile { get; set; }

        /// <summary>
        /// Gets the inter quartile range.
        /// </summary>
        public double InterQuartileRange
        {
            get
            {
                return ThirdQuartile - FirstQuartile;
            }
        }

        /// <summary>
        /// Gets or sets the time range.
        /// </summary>
        public DateRange TimeRange { get; set; }

        // http://www.codeproject.com/Articles/27340/A-User-Friendly-C-Descriptive-Statistic-Class

    }
}
