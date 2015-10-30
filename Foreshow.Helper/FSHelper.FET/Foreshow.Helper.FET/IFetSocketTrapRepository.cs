// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IFetSocketTrapRepository.cs" company="">
//   
// </copyright>
// <summary>
//   The FetSocketTrapRepository interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.FET
{
    #region

    using System.Collections.Generic;

    using Foreshow.Helper.FET.Model;

    #endregion

    /// <summary>
    /// The FetSocketTrapRepository interface.
    /// </summary>
    public interface IFetSocketTrapRepository
    {
        /// <summary>
        ///     Gets the configuration.
        /// </summary>
        /// <value>
        ///     The configuration.
        /// </value>
        LogFileConfiguration Configuration { get; }

        /// <summary>
        /// Gets all socket traps.
        /// </summary>
        /// <returns>
        /// The <see cref="FetSocketTraps"/>.
        /// </returns>
        FetSocketTraps GetAllSocketTraps();

        /// <summary>
        /// Gets all socket traps.
        /// </summary>
        /// <param name="filter">
        /// The filter.
        /// </param>
        /// <returns>
        /// The <see cref="FetSocketTraps"/>.
        /// </returns>
        FetSocketTraps GetAllSocketTraps(FetSocketTrapFilter filter);

        /// <summary>
        /// Gets the node alert group.
        /// </summary>
        /// <returns>
        /// The <see cref="List"/>.
        /// </returns>
        List<FetSocketTrapGroupView> GetNodeAlertGroup();

        /// <summary>
        /// Gets the node alert group.
        /// </summary>
        /// <param name="filter">
        /// The filter.
        /// </param>
        /// <returns>
        /// The <see cref="List"/>.
        /// </returns>
        List<FetSocketTrapGroupView> GetNodeAlertGroup(FetSocketTrapFilter filter);

        /// <summary>
        ///     Updates the raw log.
        /// </summary>
        void UpdateRawLog();

        /// <summary>
        /// The clean log folder.
        /// </summary>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        string CleanLogFolder();
    }
}