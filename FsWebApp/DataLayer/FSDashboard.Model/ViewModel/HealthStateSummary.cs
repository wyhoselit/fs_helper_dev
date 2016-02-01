// --------------------------------------------------------------------------------------------------------------------
// <copyright file="HealthStateSummary.cs" company="">
//   
// </copyright>
// <summary>
//   The health state summary.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace FsDashboard.Repository.Models.ViewModel
{
    #region

    using Foreshow.Helper;
    using Foreshow.Helper.Model;

    #endregion

    /// <summary>
    ///     The health state summary.
    /// </summary>
    public class HealthStateSummary
    {
        public HealthStateSummary()
        {
            this.CriticalCount = 0;
            this.WarningCount = 0;
            this.InformationCount = 0;
            this.OnLineCount = 0;
            this.OffLineCount = 0;
            this.UnKnownCount = 0;
            this.TotalCount = 0;
        }

        /// <summary>
        ///     Gets or sets the critical count.
        /// </summary>
        public int CriticalCount { get; set; }

        /// <summary>
        ///     Gets or sets the warning count.
        /// </summary>
        public int WarningCount { get; set; }

        /// <summary>
        ///     Gets or sets the information count.
        /// </summary>
        public int InformationCount { get; set; }

        /// <summary>
        ///     Gets or sets the on line count.
        /// </summary>
        public int OnLineCount { get; set; }

        /// <summary>
        ///     Gets or sets the off line count.
        /// </summary>
        public int OffLineCount { get; set; }

        /// <summary>
        ///     Gets or sets the un known count.
        /// </summary>
        public int UnKnownCount { get; set; }

        /// <summary>
        ///     Gets or sets the total count.
        /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        ///     Gets the critical percent.
        /// </summary>
        public virtual double CriticalPercent
        {
            get
            {
                return this.CriticalCount.Percent(this.TotalCount);
            }
        }

        /// <summary>
        ///     Gets the warning percent.
        /// </summary>
        public virtual double WarningPercent
        {
            get
            {
                return this.WarningCount.Percent(this.TotalCount);
            }
        }

        /// <summary>
        ///     Gets the information percent.
        /// </summary>
        public virtual double InformationPercent
        {
            get
            {
                return this.InformationCount.Percent(this.TotalCount);
            }
        }

        /// <summary>
        ///     Gets the on line percent.
        /// </summary>
        public virtual double OnLinePercent
        {
            get
            {
                return this.OnLineCount.Percent(this.TotalCount);
            }
        }

        /// <summary>
        ///     Gets the off line percent.
        /// </summary>
        public virtual double OffLinePercent
        {
            get
            {
                return this.OffLineCount.Percent(this.TotalCount);
            }
        }

        /// <summary>
        ///     Gets the un known percent.
        /// </summary>
        public virtual double UnKnownPercent
        {
            get
            {
                return this.UnKnownCount.Percent(this.TotalCount);
            }
        }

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