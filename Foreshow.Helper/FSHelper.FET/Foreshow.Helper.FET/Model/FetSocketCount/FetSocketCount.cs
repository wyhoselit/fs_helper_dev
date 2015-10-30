// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FetSocketCount.cs" company="">
//   
// </copyright>
// <summary>
//   The fet socket count.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.FET.Model
{
    #region

    using System;

    using Foreshow.Helper.Model;

    #endregion

    /// <summary>
    /// The fet socket count.
    /// </summary>
    [Serializable]
    public class FetSocketCount
    {
        /// <summary>
        /// Gets or sets the time stamp.
        /// </summary>
        public DateTime TimeStamp { get; set; }

        /// <summary>
        /// Gets or sets the initial.
        /// </summary>
        public string Initial { get; set; }

        /// <summary>
        /// Gets or sets the col 1.
        /// </summary>
        public string Col1 { get; set; }

        /// <summary>
        /// Gets or sets the col 2.
        /// </summary>
        public double Col2 { get; set; }

        /// <summary>
        /// Gets or sets the col 3.
        /// </summary>
        public double Col3 { get; set; }

        /// <summary>
        /// Gets or sets the col 4.
        /// </summary>
        public double Col4 { get; set; }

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