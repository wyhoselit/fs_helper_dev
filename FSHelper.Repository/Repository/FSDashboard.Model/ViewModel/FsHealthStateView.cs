// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FsPerformanceView.cs" company="">
//   
// </copyright>
// <summary>
//   The fs performance view.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace FsDashboard.Model
{
    #region

    using System;
    using System.ComponentModel;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;

    #endregion

    /// <summary>
    /// The fs health state view.
    /// </summary>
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