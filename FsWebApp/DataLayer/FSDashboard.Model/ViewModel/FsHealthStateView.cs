// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FsPerformanceView.cs" company="">
//   
// </copyright>
// <summary>
//   The fs performance view.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System;
using Foreshow.Helper;

namespace FsDashboard.Model.ViewModel
{
    #region

    

    #endregion

    /// <summary>
    ///     The fs health state view.
    /// </summary>
    [Serializable]
    public class FsHealthStateView : FsDashboardView
    {
        public FsHealthStateView()
        {
            IsHidden = true;
        }

        public override string ToString()
        {
            return this.ToJson();
        }
    }
}