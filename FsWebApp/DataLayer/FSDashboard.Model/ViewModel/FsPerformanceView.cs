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

    using System;
    using System.Reflection;

    using Foreshow.Helper;

    using log4net;

    using Newtonsoft.Json;

    using UnitConversionLib;

    #endregion

    /// <summary>
    ///     The fs performance view.
    /// </summary>
    public class FsPerformanceView : FsDashboardView
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public FsPerformanceView()
        {
            this.IsHidden = true;
            this.ObjectName = string.Empty;
            this.Unit = string.Empty;
        }

        public FsPerformanceView(string initString)
        {
            var objInfo = this.GetProperties();

            foreach (var propertyInfo in objInfo)
            {
                if (propertyInfo.PropertyType == typeof(string) && propertyInfo.CanWrite)
                {
                    propertyInfo.SetValue(this, initString);
                }
            }

        }
        public string ObjectName { get; set; }

        public string ValueColor { get; set; }

        /// <summary>
        ///     Gets or sets the unit.
        /// </summary>
        public string Unit { get; set; }

        public override string ToString()
        {
            return this.ToJsonNullIgnore();
        }
        
        
        }
}
        