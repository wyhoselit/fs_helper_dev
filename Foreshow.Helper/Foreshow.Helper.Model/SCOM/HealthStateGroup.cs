// --------------------------------------------------------------------------------------------------------------------
// <copyright file="HealthStateGroup.cs" company="">
//   
// </copyright>
// <summary>
//   The health state group.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Model.SCOM
{
    /// <summary>
    ///     The health state group.
    /// </summary>
    public class HealthStateGroup
    {
        /// <summary>
        ///     Gets or sets the scom health state.
        /// </summary>
        public SCOMHealthState SCOMHealthState { get; set; }

        /// <summary>
        ///     Gets or sets the count.
        /// </summary>
        public int Count { get; set; }
    }
}