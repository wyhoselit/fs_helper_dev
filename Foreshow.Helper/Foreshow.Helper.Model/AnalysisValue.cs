using System;

namespace Foreshow.Helper.Model
{
    /// <summary>
    ///     The analysis.
    /// </summary>
    [Serializable]
    public class AnalysisValue
    {
        /// <summary>
        ///     The complete case.
        /// </summary>
        public uint CompleteCase { get; set; } = 0;

        /// <summary>
        ///     The count.
        /// </summary>
        public uint SampleCount { get; set; } = 0;

        /// <summary>
        ///     Gets or sets the min.
        /// </summary>
        public double Min { get; set; } = 0;

        /// <summary>
        ///     Gets or sets the max.
        /// </summary>
        public double Max { get; set; } = 0;

        /// <summary>
        ///     Gets or sets the avg.
        /// </summary>
        public double Avg { get; set; } = 0;

        /// <summary>
        ///     Gets the range.
        /// </summary>
        public double Range => Max - Min;

        /// <summary>
        ///     Gets or sets the sum.
        /// </summary>
        public double Sum { get; set; } = 0;

        /// <summary>
        ///     Gets or sets the mean.
        /// </summary>
        public double Mean { get; set; } = 0;

        /// <summary>
        ///     Gets or sets the standard deviation.
        /// </summary>
        public double StandardDeviation { get; set; } = 0;

        /// <summary>
        ///     Gets or sets the median.
        /// </summary>
        public double Median { get; set; } = 0;

        /// <summary>
        ///     Gets or sets the first quartile.
        /// </summary>
        public double FirstQuartile { get; set; } = 0;

        /// <summary>
        ///     Gets or sets the third quartile.
        /// </summary>
        public double ThirdQuartile { get; set; } = 0;

        /// <summary>
        ///     Gets the inter quartile range.
        /// </summary>
        public double InterQuartileRange => ThirdQuartile - FirstQuartile;

        /// <summary>
        ///     Gets or sets the time range.
        /// </summary>
        public DateRange TimeRange { get; set; } =
            new DateRange(DateTime.Now, DateTime.Now);
    }
}