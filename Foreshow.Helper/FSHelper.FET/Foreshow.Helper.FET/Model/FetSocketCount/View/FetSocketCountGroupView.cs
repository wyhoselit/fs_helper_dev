// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FetSocketCountGroupView.cs" company="">
//   
// </copyright>
// <summary>
//   The fet socket count group view.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.FET.Model
{
    #region

    using System.Linq;

    #endregion

    /// <summary>
    /// The fet socket count group view.
    /// </summary>
    public class FetSocketCountGroupView
    {
        /// <summary>
        /// Gets or sets the initial.
        /// </summary>
        public string Initial { get; set; }

        /// <summary>
        /// Gets or sets the col 1.
        /// </summary>
        public string Col1 { get; set; }

        /// <summary>
        /// Gets or sets the count.
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// Gets or sets the fet socket counts.
        /// </summary>
        public FetSocketCounts FetSocketCounts { get; set; }

        /// <summary>
        /// Gets the get last socket count.
        /// </summary>
        public virtual FetSocketCount GetLastSocketCount
        {
            get
            {
                return FetSocketCounts.OrderBy(o => o.TimeStamp).Last();
            }
        }
    }
}