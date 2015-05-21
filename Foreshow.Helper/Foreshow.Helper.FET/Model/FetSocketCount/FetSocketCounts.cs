#region

using System;
using System.Collections.Generic;
using System.Linq;
using Foreshow.Helper.Model;

#endregion

namespace Foreshow.Helper.FET.Model
{
    [Serializable]
    public class FetSocketCounts : List<FetSocketCount>
    {
        public virtual DateRange TimeRange
        {
            get
            {
                try
                {
                    return DateRange.Range(
                        this.Min(s => s.TimeStamp)
                        , this.Max(s => s.TimeStamp));
                }
                catch (Exception)
                {
                    return new DateRange(null, null);
                }
            }
        }
    }
}