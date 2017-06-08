// --------------------------------------------------------------------------------------------------------------------
// <copyright file="HealthStateSummary.cs" company="">
//   
// </copyright>
// <summary>
//   The health state summary.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System;
using Foreshow.Helper;
using Foreshow.Helper.Model;

namespace FsDashboard.Model.ViewModel
{

    #region

    #endregion

    /// <summary>
    ///     The health state summary.
    /// </summary>
    [Serializable]
    public class HealthStateSummary
    {
        /// <summary>
        ///     Gets or sets the critical count.
        /// </summary>
        public int CriticalCount { get; set; } = 0;

        public string CriticalColor { get; set; } = string.Empty;

        /// <summary>
        ///     Gets or sets the warning count.
        /// </summary>
        public int WarningCount { get; set; } = 0;

        public string WarningColor { get; set; } = string.Empty;

        /// <summary>
        ///     Gets or sets the information count.
        /// </summary>
        public int InformationCount { get; set; } = 0;

        public string InformationColor { get; set; } = string.Empty;

        /// <summary>
        ///     Gets or sets the on line count.
        /// </summary>
        public int OnLineCount { get; set; } = 0;

        public string OnLineColor { get; set; } = string.Empty;

        /// <summary>
        ///     Gets or sets the off line count.
        /// </summary>
        public int OffLineCount { get; set; } = 0;

        public string OffLineColor { get; set; } = string.Empty;

        /// <summary>
        ///     Gets or sets the un known count.
        /// </summary>
        public int UnKnownCount { get; set; } = 0;

        public string UnKnownColor { get; set; } = string.Empty;

        /// <summary>
        ///     Gets or sets the total count.
        /// </summary>
        public int TotalCount { get; set; } = 0;

        /// <summary>
        ///     Gets the critical percent.
        /// </summary>
        public virtual double CriticalPercent
        {
            get
            {
                if (CriticalCount > 0 && TotalCount > 0)
                {
                    return CriticalCount
                        .Percent(TotalCount)
                        .Round();
                }

                return 0;
            }
        }

        public string CriticalPercentColor { get; set; } = string.Empty;
        public virtual double NotCriticalPercent => 100 - CriticalPercent;
        public string NotCriticalPercentColor { get; set; } = string.Empty;

        /// <summary>
        ///     Gets the warning percent.
        /// </summary>
        public virtual double WarningPercent
        {
            get
            {
                if (WarningCount > 0 && TotalCount > 0)
                {
                    return WarningCount.Percent(TotalCount).Round();
                }
                return 0;
            }
        }

        public string WarningPercentColor { get; set; } = string.Empty;

        /// <summary>
        ///     Gets the information percent.
        /// </summary>
        public virtual double InformationPercent
        {
            get
            {
                if (InformationCount > 0 && TotalCount > 0)
                {
                    return InformationCount.Percent(TotalCount).Round();
                }
                return 0;
            }
        }

        public string InformationPercentColor { get; set; } = string.Empty;

        /// <summary>
        ///     Gets the on line percent.
        /// </summary>
        public virtual double OnLinePercent
        {
            get
            {
                if (OnLineCount > 0 && TotalCount > 0)
                {
                    return OnLineCount.Percent(TotalCount).Round();
                }
                return 0;
            }
        }

        public string OnLinePercentColor { get; set; } = string.Empty;

        /// <summary>
        ///     Gets the off line percent.
        /// </summary>
        public virtual double OffLinePercent
        {
            get
            {
                if (OffLineCount > 0 && TotalCount > 0)
                {
                    return OffLineCount.Percent(TotalCount).Round();
                }
                return 0;
            }
        }

        public string OffLinePercentColor { get; set; } = string.Empty;
        public virtual double NotOffLinePercent => 100 - OffLinePercent;

        /// <summary>
        ///     Gets the un known percent.
        /// </summary>
        public virtual double UnKnownPercent
        {
            get
            {
                if (UnKnownCount > 0 && TotalCount > 0)
                {
                    return UnKnownCount.Percent(TotalCount).Round();
                }
                return 0;
            }
        }

        public string UnKnownPercentColor { get; set; } = string.Empty;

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