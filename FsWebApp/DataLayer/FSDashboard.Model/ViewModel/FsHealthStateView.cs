// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FsPerformanceView.cs" company="">
//   
// </copyright>
// <summary>
//   The fs performance view.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace FsDashboard.Model.ViewModel
{
    #region

    using Foreshow.Helper;

    using FsDashboard.Model.ViewModel;

    #endregion

    /// <summary>
    ///     The fs health state view.
    /// </summary>
    public class FsHealthStateView : FsDashboardView
    {
        public FsHealthStateView()
        {
            this.IsHidden = true;
        }

        public override string ToString()
        {
            return this.ToJson();
        }
    }
}