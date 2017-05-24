// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TopNHealthStateAnalysisView.cs" company="">
//   
// </copyright>
// <summary>
//   The top n health state analysis view.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System;

namespace FsDashboard.Model.ViewModel
{
    #region

    using Foreshow.Helper;
    using Foreshow.Helper.Model;

    #endregion

    /// <summary>
    ///     The top n health state analysis view.
    /// </summary>
    [Serializable]
    public class TopNHealthStateAnalysisView : TopNAnalysisView
    {
        /// <summary>
        ///     The to string.
        /// </summary>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public override string ToString()
        {
            return this.ToJson(JsonFormatting.Indented);
        }
    }
}