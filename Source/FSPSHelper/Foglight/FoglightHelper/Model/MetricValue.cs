using System;
using FSPSHelper.Helper;

namespace FoglightHelper.Model
{
    public class MetricValue
    {
        public double StartTimeRaw { get; set; }
        public DateTime StartTime => StartTimeRaw.UnixMillisecondToDateTime().ToLocalTime();

        public double EndTimeRaw { get; set; }
        public DateTime EndTime => EndTimeRaw.UnixMillisecondToDateTime().ToLocalTime();

        public double PeriodStartRaw { get; set; }
        public DateTime PeriodStart => PeriodEndRaw.UnixMillisecondToDateTime().ToLocalTime();

        public double PeriodEndRaw { get; set; }
        public DateTime PeridEnd => PeriodEndRaw.UnixMillisecondToDateTime().ToLocalTime();

        public double SampledPeriodRaw { get; set; }

        public double Count { get; set; }

        //20 10 04
        public double Sum => SumRaw.Formula(Formula);

        public double Min => MinRaw.Formula(Formula);

        public double Max => MaxRaw.Formula(Formula);

        public double Avg => AvgRaw.Formula(Formula);

        public double SumSquares => SumSquaresRaw.Formula(Formula);

        public double StdDev => StdDevRaw.Formula(Formula);

        public double SumRaw { get; set; }
        public double MinRaw { get; set; }

        public double MaxRaw { get; set; }

        public double AvgRaw { get; set; }

        public double SumSquaresRaw { get; set; }

        public double StdDevRaw { get; set; }

        public string Formula { get; set; }

        //"startTime": 1600934103448,
        //"endTime": 1601019604056,
        //"periodStart": 1600934103448,
        //"periodEnd": 1601019604056,
        //"sampledPeriod": 85785000,
        //"value": {
        //    "count": 4275,
        //    "sum": 41322.279999999984,
        //    "min": 3.99,
        //    "max": 26.99,
        //    "avg": 9.666030409356722,
        //    "sumSquares": 430135.6272000001,
        //    "stdDev": 2.6803688380234694
        //}
    }
}