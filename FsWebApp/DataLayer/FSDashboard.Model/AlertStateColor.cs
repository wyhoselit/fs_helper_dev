// --------------------------------------------------------------------------------------------------------------------
// <copyright file="AlertStateColor.cs" company="">
//   
// </copyright>
// <summary>
//   The alert state color.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace FsDashboard.Repository.Models
{
    #region

    using System.Drawing;

    #endregion

    /// <summary>
    ///     The alert state color.
    /// </summary>
    public class AlertStateColor
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="AlertStateColor" /> class.
        /// </summary>
        public AlertStateColor()
        {
            this.OnLineColor = Color.LimeGreen;
            this.CriticalColor = Color.MediumVioletRed;
            this.WarningColor = Color.DarkOrange;
            this.Unknown = Color.Gray;
            this.InformationColor = Color.DodgerBlue;
            this.OffLineColor = Color.Crimson;
        }

        public Color OnLineColor { get; set; }

        /// <summary>
        ///     Gets or sets the critical color.
        /// </summary>
        public Color CriticalColor { get; set; }

        /// <summary>
        ///     Gets or sets the warning color.
        /// </summary>
        public Color WarningColor { get; set; }

        /// <summary>
        ///     Gets or sets the information color.
        /// </summary>
        public Color InformationColor { get; set; }

        /// <summary>
        ///     Gets or sets the unknown.
        /// </summary>
        public Color Unknown { get; set; }

        /// <summary>
        ///     Gets or sets the good.
        /// </summary>
        public Color OffLineColor { get; set; }
    }
}