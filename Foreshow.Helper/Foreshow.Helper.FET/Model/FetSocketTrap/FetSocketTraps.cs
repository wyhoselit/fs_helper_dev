#region

using System;
using System.Collections.Generic;
using System.Linq;
using Foreshow.Helper.Model;

#endregion

namespace Foreshow.Helper.FET.Model
{
    [Serializable]
    public class FetSocketTraps : List<FetSocketTrap>
    {
        public virtual DateRange LastOccurrenceDateRange
        {
            get
            {
                try
                {
                    return DateRange.Range(
                        this.Min(s => s.LastOccurrence), 
                        this.Max(s => s.LastOccurrence));
                }
                catch (Exception)
                {
                    return new DateRange(null, null);
                }
            }
        }

        public virtual DateRange TimeStampRange
        {
            get
            {
                try
                {
                    return DateRange.Range(this.Min(s => s.TimeStamp), this.Max(s => s.TimeStamp));
                }
                catch (Exception)
                {
                    return new DateRange(null, null);
                }
            }
        }

        public string Information
        {
            get
            {
                var occurenceRange = LastOccurrenceDateRange.ToTimeRange();
                var timeRange = TimeStampRange.ToTimeRange();
                return "Number of FetSocketTrap: {0}\n Collection Period: {1}\n Occurence Range: {2}"
                    .FormatString(
                        Count,
                        timeRange,
                        occurenceRange
                    );
            }
        }

        public override string ToString()
        {
            return this.ToJson(JsonFormatting.Indented);
        }
    }
}