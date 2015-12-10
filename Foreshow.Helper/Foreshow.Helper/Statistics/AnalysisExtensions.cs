using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper.Model;
using log4net;

namespace Foreshow.Helper.Statistics
{
    public static class AnalysisExtensions
    {
        /// <summary>
        ///     The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);


        public static double? Average(this IEnumerable<double?> list)
        {
            var vals = list.ToList();
            if (vals.All(n => n < 0 || n.IsNull()))
            {
                return -1;
            }

            return vals.Where(v => v > 0).Average(x => x) ?? double.NaN;
        }


        public static double? Sum(this IEnumerable<double?> list)
        {
            var vals = list.ToList();
            if (vals.All(n => n < 0 || n.IsNull()))
            {
                return -1;
            }

            return vals.Where(v => v > 0).Sum(x => x) ?? double.NaN;
        }

        public static AnalysisValue GetAnalysisData(this IEnumerable<double?> dataset)
        {
            return dataset.Where(n => n >= 0).Select(s => s.GetValueOrDefault()).ToList().GetAnalysisData();
        }

        public static AnalysisValue GetAnalysisData(this IEnumerable<double> dataset)
        {
            var analysis = new AnalysisValue();
            analysis.SampleCount = (uint) dataset.Count();
            // Complete only value >=0 in our case.
            var completeSet = dataset.Where(nc => nc >= 0).ToList();
            try
            {
                if (completeSet.Count > 0)
                {
                    analysis.CompleteCase = (uint)completeSet.Count;
                    analysis.Min = completeSet.Min();
                    analysis.Max = completeSet.Max();
                    analysis.Avg = completeSet.Average();
                    analysis.Sum = completeSet.Sum();
                    analysis.Mean = completeSet.Mean();
                    analysis.StandardDeviation = completeSet.StandardDeviation();
                    analysis.Median = completeSet.Median();
                    analysis.FirstQuartile = completeSet.FirstQuartile();
                    analysis.ThirdQuartile = completeSet.ThirdQuartile();
                }
            }
            catch (Exception exp)
            {
                Logger.Error("Data : {0}".FormatString(completeSet.ToJsonNullIgnore()));
                Logger.Error("GetAnalysisData: Error Get analysis", exp);
            }

            return analysis;
        }

    }
}
