#region

using Itenso.TimePeriod;

#endregion

namespace Foreshow.Helper.FET.Model
{
    public class Analysis
    {
        public uint CompleteCase;
        public uint Count;

        public double Min { get; set; }
        public double Max { get; set; }
        public double Avg { get; set; }

        public double Range
        {
            get { return Max - Min; }
        }

        public double Sum { get; set; }

        public double Mean { get; set; }
        public double StandardDeviation { get; set; }
        public double Median { get; set; }

        public double FirstQuartile { get; set; }
        public double ThirdQuartile { get; set; }

        public double InterQuartileRange
        {
            get { return ThirdQuartile - FirstQuartile; }
        }

        public TimeRange TimeRange { get; set; }

        //http://www.codeproject.com/Articles/27340/A-User-Friendly-C-Descriptive-Statistic-Class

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
                    "Mean: {0}\t Median: {1}\n".FormatString(
                        Mean, Median, StandardDeviation
                        ),
                    "StandardDeviation: {0}\n".FormatString(StandardDeviation),
                    "FirstQuartile: {0} \t ThirdQuartile: {1}\n"
                        .FormatString(FirstQuartile, ThirdQuartile),
                    " InterQuartileRange: {0} ".FormatString(InterQuartileRange)
                    );
                return info;
            }
        }
    }
}