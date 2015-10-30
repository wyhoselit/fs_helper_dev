// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IFileHelper.cs" company="">
//   
// </copyright>
// <summary>
//   File Helper
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Windows
{
    #region

    using System.Collections.Generic;
    using System.IO;

    using Foreshow.Helper.Model;

    #endregion

    /// <summary>
    ///     File Helper
    /// </summary>
    public interface IFileHelper
    {
        /// <summary>
        /// Gets all files.
        /// </summary>
        /// <param name="directory">
        /// The directory.
        /// </param>
        /// <param name="endsWithList">
        /// The ends with list.
        /// </param>
        /// <param name="searchOption">
        /// The search option.
        /// </param>
        /// <returns>
        /// The <see cref="List"/>.
        /// </returns>
        List<string> GetAllFiles(
            string directory, 
            List<string> endsWithList, 
            SearchOption searchOption = SearchOption.TopDirectoryOnly);

        /// <summary>
        /// Gets all files.
        /// </summary>
        /// <param name="directory">
        /// The directory.
        /// </param>
        /// <param name="endsWithList">
        /// The ends with list.
        /// </param>
        /// <param name="searchOption">
        /// The search option.
        /// </param>
        /// <returns>
        /// The <see cref="List"/>.
        /// </returns>
        List<string> GetAllFiles(
            string directory, 
            string endsWithList, 
            SearchOption searchOption = SearchOption.TopDirectoryOnly);

        /// <summary>
        /// Gets the files information.
        /// </summary>
        /// <param name="path">
        /// The path.
        /// </param>
        /// <param name="searchPattern">
        /// The search pattern.
        /// </param>
        /// <param name="searchOption">
        /// The search option.
        /// </param>
        /// <returns>
        /// The <see cref="IEnumerable"/>.
        /// </returns>
        IEnumerable<FileInfo> GetFilesInfo(
            string path, 
            string searchPattern, 
            SearchOption searchOption = SearchOption.TopDirectoryOnly);

        /// <summary>
        /// Gets the files information.
        /// </summary>
        /// <param name="path">
        /// The path.
        /// </param>
        /// <param name="searchPatterns">
        /// The search patterns.
        /// </param>
        /// <param name="searchOption">
        /// The search option.
        /// </param>
        /// <returns>
        /// The <see cref="IEnumerable"/>.
        /// </returns>
        IEnumerable<FileInfo> GetFilesInfo(
            string path, 
            List<string> searchPatterns, 
            SearchOption searchOption = SearchOption.TopDirectoryOnly);

        /// <summary>
        /// Moves the file.
        /// </summary>
        /// <param name="source">
        /// The source.
        /// </param>
        /// <param name="target">
        /// The target.
        /// </param>
        /// <param name="waitForUnlockTime">
        /// The wait for unlock time.
        /// </param>
        /// <returns>
        /// The <see cref="OperationStatus"/>.
        /// </returns>
        OperationStatus MoveFile(string source, string target, int waitForUnlockTime = 0);

        /// <summary>
        /// Deletes the file.
        /// </summary>
        /// <param name="filePath">
        /// The file path.
        /// </param>
        /// <param name="waitForUnlockTime">
        /// The wait for unlock time.
        /// </param>
        /// <returns>
        /// The <see cref="OperationStatus"/>.
        /// </returns>
        OperationStatus DeleteFile(string filePath, int waitForUnlockTime = 0);

        /// <summary>
        /// Determines whether [is file locked] [the specified file path].
        /// </summary>
        /// <param name="filePath">
        /// The file path.
        /// </param>
        /// <param name="retryTime">
        /// The retry time.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        bool IsFileLocked(string filePath, int retryTime = 0);

        /// <summary>
        /// Tries the open read.
        /// </summary>
        /// <param name="path">
        /// The path.
        /// </param>
        /// <param name="timeout">
        /// The timeout.
        /// </param>
        /// <param name="file">
        /// The file.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        bool TryOpenRead(string path, int timeout, out FileStream file);
    }
}