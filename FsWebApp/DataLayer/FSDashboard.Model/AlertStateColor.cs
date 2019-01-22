// --------------------------------------------------------------------------------------------------------------------
// <copyright file="AlertStateColor.cs" company="">
//   
// </copyright>
// <summary>
//   The alert state color.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System.Drawing;

namespace FsDashboard.Model
{
    #region

    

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
            OnLineColor = Color.LimeGreen;
            CriticalColor = Color.MediumVioletRed;
            WarningColor = Color.DarkOrange;
            Unknown = Color.Gray;
            InformationColor = Color.DodgerBlue;
            OffLineColor = Color.Crimson;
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