// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IFetSocketCountRepository.cs" company="">
//   
// </copyright>
// <summary>
//   The FetSocketCountRepository interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.FET
{
    #region

    using System.Collections.Generic;

    using Foreshow.Helper.FET.Model;

    #endregion

    /// <summary>
    /// The FetSocketCountRepository interface.
    /// </summary>
    public interface IFetSocketCountRepository
    {
        // http://stackoverflow.com/questions/2302220/extract-method-to-already-existing-interface-with-resharper
        // Ctrl+Shift+R to access the refactoring menu then choose Pull Members Up...
        /// <summary>
        /// The get all fet socket counts.
        /// </summary>
        /// <returns>
        /// The <see cref="FetSocketCounts"/>.
        /// </returns>
        FetSocketCounts GetAllFetSocketCounts();

        /// <summary>
        /// The get all fet socket counts.
        /// </summary>
        /// <param name="filter">
        /// The filter.
        /// </param>
        /// <returns>
        /// The <see cref="FetSocketCounts"/>.
        /// </returns>
        FetSocketCounts GetAllFetSocketCounts(FetSocketCountFilter filter);

        /// <summary>
        /// The update raw log.
        /// </summary>
        void UpdateRawLog();

        /// <summary>
        /// The clean log folder.
        /// </summary>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        string CleanLogFolder();

        /// <summary>
        /// The get initial col group.
        /// </summary>
        /// <returns>
        /// The <see cref="List"/>.
        /// </returns>
        List<FetSocketCountGroupView> GetInitialColGroup();

        /// <summary>
        /// The get initial col group.
        /// </summary>
        /// <param name="filter">
        /// The filter.
        /// </param>
        /// <returns>
        /// The <see cref="List"/>.
        /// </returns>
        List<FetSocketCountGroupView> GetInitialColGroup(FetSocketCountFilter filter);
    }
}