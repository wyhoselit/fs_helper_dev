// --------------------------------------------------------------------------------------------------------------------
// <copyright file="LabeledString.cs" company="">
//   
// </copyright>
// <summary>
//   The labeled string.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Model
{
    #region

    using System.Collections.Generic;

    #endregion

    /// <summary>
    ///     The labeled string.
    /// </summary>
    public class LabeledString
    {
        /// <summary>
        ///     Gets or sets the label.
        /// </summary>
        public string Label { get; set; }

        /// <summary>
        ///     Gets or sets the count.
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        ///     Gets or sets the members.
        /// </summary>
        public List<string> Members { get; set; }
    }
}