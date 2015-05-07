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
            get { return new DateRange(this.Min(s => s.LastOccurrence), this.Max(s => s.LastOccurrence)); }
        }

        public string Information
        {
            get
            {
                var timeRange = LastOccurrenceDateRange.ToTimeRange();
                return "Number of FetSocketTrap: {0}\n Collection Period: {1}"
                    .FormatString(
                        Count,
                        timeRange
                    );
            }
        }
    }
}