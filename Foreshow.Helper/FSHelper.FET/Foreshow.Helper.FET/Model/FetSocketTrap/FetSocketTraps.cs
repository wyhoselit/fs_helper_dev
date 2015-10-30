// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FetSocketTraps.cs" company="">
//   
// </copyright>
// <summary>
//   The fet socket traps.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.FET.Model
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Foreshow.Helper.Model;

    #endregion

    /// <summary>
    /// The fet socket traps.
    /// </summary>
    [Serializable]
    public class FetSocketTraps : List<FetSocketTrap>
    {
        /// <summary>
        /// Gets the last occurrence date range.
        /// </summary>
        public virtual DateRange LastOccurrenceDateRange
        {
            get
            {
                try
                {
                    return DateRange.Range(this.Min(s => s.LastOccurrence), this.Max(s => s.LastOccurrence));
                }
                catch (Exception)
                {
                    return new DateRange(null, null);
                }
            }
        }

        /// <summary>
        /// Gets the date range.
        /// </summary>
        public virtual DateRange DateRange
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

        /// <summary>
        /// Gets the information.
        /// </summary>
        public string Information
        {
            get
            {
                var occurenceRange = LastOccurrenceDateRange.ToTimeRange();
                var timeRange = DateRange.ToTimeRange();
                return "Number of FetSocketTrap: {0}\n Collection Period: {1}\n Occurence Range: {2}".FormatString(
                    Count, 
                    timeRange, 
                    occurenceRange);
            }
        }

        /// <summary>
        /// The to string.
        /// </summary>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        public override string ToString()
        {
            return this.ToJson(JsonFormatting.Indented);
        }
    }
}