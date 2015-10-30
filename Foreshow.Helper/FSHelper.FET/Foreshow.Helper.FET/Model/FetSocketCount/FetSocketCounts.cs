// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FetSocketCounts.cs" company="">
//   
// </copyright>
// <summary>
//   The fet socket counts.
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
    /// The fet socket counts.
    /// </summary>
    [Serializable]
    public class FetSocketCounts : List<FetSocketCount>
    {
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
    }
}