// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FsPerformanceView.cs" company="">
//   
// </copyright>
// <summary>
//   The fs performance view.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System;
using System.Reflection;
using Foreshow.Helper;
using log4net;

namespace FsDashboard.Model.ViewModel
{

    #region

    #endregion

    /// <summary>
    ///     The fs performance view.
    /// </summary>
    [Serializable]
    public class FsPerformanceView : FsDashboardView
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public FsPerformanceView()
        {
        }

        public FsPerformanceView(string initString)
        {
            var objInfo = this.GetProperties();

            foreach (var propertyInfo in objInfo)
            {
                if (propertyInfo.PropertyType == typeof (string) && propertyInfo.CanWrite)
                {
                    propertyInfo.SetValue(this, initString);
                }
            }
        }

        public string ObjectName { get; set; } = string.Empty;
        public string ValueColor { get; set; } = string.Empty;
        public string ValueTextColor => ValueColor.ToIdealTextColor();

        /// <summary>
        ///     Gets or sets the unit.
        /// </summary>
        public string Unit { get; set; } = string.Empty;

        public override string ToString()
        {
            return this.ToJsonNullIgnore();
        }
    }
}