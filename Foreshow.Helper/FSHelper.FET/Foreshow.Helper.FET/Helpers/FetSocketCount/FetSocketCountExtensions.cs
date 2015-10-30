// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FetSocketCountExtensions.cs" company="">
//   
// </copyright>
// <summary>
//   The fet socket count extensions.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.FET.Helpers
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Foreshow.Helper.FET.Model;

    using log4net;

    #endregion

    /// <summary>
    /// The fet socket count extensions.
    /// </summary>
    public static class FetSocketCountExtensions
    {
        /// <summary>
        /// The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(typeof(FetSocketTrapExtensions));

        /// <summary>
        /// The to fet socket counts.
        /// </summary>
        /// <param name="listCounts">
        /// The list counts.
        /// </param>
        /// <returns>
        /// The <see cref="FetSocketCounts"/>.
        /// </returns>
        public static FetSocketCounts ToFetSocketCounts(this IEnumerable<FetSocketCount> listCounts)
        {
            var fetSocketCounts = new FetSocketCounts();
            fetSocketCounts.AddRange(listCounts);
            return fetSocketCounts;
        }

        /// <summary>
        /// The filter.
        /// </summary>
        /// <param name="countsList">
        /// The counts list.
        /// </param>
        /// <param name="filter">
        /// The filter.
        /// </param>
        /// <returns>
        /// The <see cref="FetSocketCounts"/>.
        /// </returns>
        public static FetSocketCounts Filter(this IEnumerable<FetSocketCount> countsList, FetSocketCountFilter filter)
        {
            try
            {
                if (filter.IsEmpty())
                {
                    Logger.Debug("Filter: No Filter return All.");

                    // no filter Return all.
                    return countsList.ToFetSocketCounts();
                }

                if (!filter.Initial.IsEmpty() && !filter.Initial.Trim().IsEmpty())
                {
                    filter.Initials.AddRange(filter.Initial.Trim().Split(filter.SplitBy));
                }

                // if add also update filter empty.
                return
                    countsList.Where(
                        t =>
                        (!filter.Initials.Any()
                         || filter.Initials.Any(f => t.Initial.Contains(f, StringComparison.OrdinalIgnoreCase)))
                        && (filter.Col1.IsEmpty()
                            || (t.Col1 ?? string.Empty).ToLower().Contains((filter.Col1 ?? string.Empty).ToLower()))
                        && (!filter.Col2.IsNotNull() || filter.Col2.Includes(t.Col2))
                        && (!filter.Col3.IsNotNull() || filter.Col3.Includes(t.Col3))
                        && (!filter.Col4.IsNotNull() || filter.Col4.Includes(t.Col4))
                        && (filter.TimeStampRange.IsNull()
                            || filter.TimeStampRange.ToTimeRange().HasInside(t.TimeStamp)))
                        .ToList()
                        .ToFetSocketCounts();
            }
            catch (Exception exp)
            {
                Logger.Error("Filter: FetSocketCounts Filter Error", exp);
                return new FetSocketCounts();
            }
        }
    }
}