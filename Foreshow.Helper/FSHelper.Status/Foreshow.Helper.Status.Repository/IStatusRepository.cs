// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IStatusRepository.cs" company="">
//   
// </copyright>
// <summary>
//   The StatusRepository interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Status.Repository
{
    #region

    using System;
    using System.Collections.Generic;

    using Foreshow.Helper.Model;
    using Foreshow.Helper.Status.Model;

    #endregion

    /// <summary>
    /// The StatusRepository interface.
    /// </summary>
    public interface IStatusRepository
    {
        // Ctrl+Shift+R to access the refactoring menu then choose Pull Members Up...

        /// <summary>
        /// Gets the status server configuration.
        /// </summary>
        StatusServerConfiguration StatusServerConfiguration { get; }

        /// <summary>
        /// The get data entry by id.
        /// </summary>
        /// <param name="id">
        /// The id.
        /// </param>
        /// <returns>
        /// The <see cref="DataEntry"/>.
        /// </returns>
        DataEntry GetDataEntryById(int id);

        /// <summary>
        /// The data entry delete by path time.
        /// </summary>
        /// <param name="path">
        /// The path.
        /// </param>
        /// <param name="dateTime">
        /// The date time.
        /// </param>
        /// <returns>
        /// The <see cref="OperationStatus"/>.
        /// </returns>
        OperationStatus DataEntryDeleteByPathTime(string path, DateTime dateTime);

        /// <summary>
        /// The get data entries by path.
        /// </summary>
        /// <param name="path">
        /// The path.
        /// </param>
        /// <returns>
        /// The <see cref="List"/>.
        /// </returns>
        List<DataEntry> GetDataEntriesByPath(string path);

        /// <summary>
        /// The get data entries by path time.
        /// </summary>
        /// <param name="path">
        /// The path.
        /// </param>
        /// <param name="dateTime">
        /// The date time.
        /// </param>
        /// <returns>
        /// The <see cref="List"/>.
        /// </returns>
        List<DataEntry> GetDataEntriesByPathTime(string path, DateTime dateTime);

        /// <summary>
        /// The data entry insert.
        /// </summary>
        /// <param name="dataEntries">
        /// The data entries.
        /// </param>
        /// <returns>
        /// The <see cref="OperationStatus"/>.
        /// </returns>
        OperationStatus DataEntryInsert(List<DataEntry> dataEntries);

        /// <summary>
        /// The data entry delete duplicate.
        /// </summary>
        /// <param name="dataEntries">
        /// The data entries.
        /// </param>
        /// <returns>
        /// The <see cref="OperationStatus"/>.
        /// </returns>
        OperationStatus DataEntryDeleteDuplicate(List<DataEntry> dataEntries);

        /// <summary>
        /// The database grooming.
        /// </summary>
        /// <returns>
        /// The <see cref="OperationStatus"/>.
        /// </returns>
        OperationStatus DatabaseGrooming();
    }
}