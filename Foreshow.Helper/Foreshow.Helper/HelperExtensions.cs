using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper.Model;
using log4net;

namespace Foreshow.Helper
{
   public static  class HelperExtensions
   {
       private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// Gets the infomation.
        /// </summary>
        public static string Infomation(this AnalysisValue analysis)
        {

            var info = string.Empty;
            info = info.Add(
                "Time Range: {0}\n".FormatString(analysis.TimeRange.ToTimeRange()),
                "Total Count: {0}\n".FormatString(analysis.SampleCount),
                "Complete Case: {0}\n".FormatString(analysis.CompleteCase),
                "Min: {0}\t Max: {1}\t Average: {2}\n".FormatString(analysis.Min, analysis.Max, analysis.Avg),
                "Range: {0}\t Sum: {1}\n".FormatString(analysis.Range, analysis.Sum),
                "Mean: {0}\t Median: {1}\n".FormatString(analysis.Mean, analysis.Median, analysis.StandardDeviation),
                "StandardDeviation: {0}\n".FormatString(analysis.StandardDeviation),
                "FirstQuartile: {0} \t ThirdQuartile: {1}\n".FormatString(analysis.FirstQuartile, analysis.ThirdQuartile),
                " InterQuartileRange: {0} ".FormatString(analysis.InterQuartileRange));
            return info;
        }

    }
}
