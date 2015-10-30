// --------------------------------------------------------------------------------------------------------------------
// <copyright file="Analysis.cs" company="">
//   
// </copyright>
// <summary>
//   The analysis.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.FET.Model
{
    #region

    using Itenso.TimePeriod;

    #endregion

    /// <summary>
    /// The analysis.
    /// </summary>
    public class Analysis
    {
        /// <summary>
        /// The complete case.
        /// </summary>
        public uint CompleteCase;

        /// <summary>
        /// The count.
        /// </summary>
        public uint Count;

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
        public TimeRange TimeRange { get; set; }

        // http://www.codeproject.com/Articles/27340/A-User-Friendly-C-Descriptive-Statistic-Class

        /// <summary>
        /// Gets the infomation.
        /// </summary>
        public string Infomation
        {
            get
            {
                var info = string.Empty;
                info = info.Add(
                    "Time Range: {0}\n".FormatString(TimeRange), 
                    "Total Count: {0}\n".FormatString(Count), 
                    "Complete Case: {0}\n".FormatString(CompleteCase), 
                    "Min: {0}\t Max: {1}\t Average: {2}\n".FormatString(Min, Max, Avg), 
                    "Range: {0}\t Sum: {1}\n".FormatString(Range, Sum), 
                    "Mean: {0}\t Median: {1}\n".FormatString(Mean, Median, StandardDeviation), 
                    "StandardDeviation: {0}\n".FormatString(StandardDeviation), 
                    "FirstQuartile: {0} \t ThirdQuartile: {1}\n".FormatString(FirstQuartile, ThirdQuartile), 
                    " InterQuartileRange: {0} ".FormatString(InterQuartileRange));
                return info;
            }
        }
    }
}