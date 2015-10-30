// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FileHelper.cs" company="">
//   
// </copyright>
// <summary>
//   File Helper
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Windows
{
    #region

    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Runtime.InteropServices;
    using System.Threading;

    using Foreshow.Helper.Model;

    using log4net;

    #endregion

    /// <summary>
    ///     File Helper
    /// </summary>
    public class FileHelper : IFileHelper
    {
        /// <summary>
        ///     The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(typeof(FileHelper));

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
        public bool TryOpenRead(string path, int timeout, out FileStream file)
        {
            // FileStream file;
            // if (TryOpenRead("filepath/filename", 5, out file))
            // {
            // using (file)
            // using (StreamReader reader = new StreamReader(file))
            // {
            // // do something 
            // }
            // }
            var isLocked = true;
            var condition = true;
            do
            {
                try
                {
                    file = File.OpenRead(path);
                    return true;
                }
                catch (IOException e)
                {
                    var errorCode = Marshal.GetHRForException(e) & ((1 << 16) - 1);
                    isLocked = errorCode == 32 || errorCode == 33;
                    condition = isLocked && timeout > 0;
                    if (condition)
                    {
                        // we only wait if the file is locked. If the exception is of any other type, there's no point on keep trying. just return false and null;
                        timeout--;
                        Thread.Sleep(1000);
                    }
                }
            }
            while (condition);
            file = null;
            return false;
        }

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
        public bool IsFileLocked(string filePath, int retryTime = 0)
        {
            // http://stackoverflow.com/questions/1304/how-to-check-for-file-lock
            var condition = true;
            var isLocked = true;
            do
            {
                try
                {
                    if (!File.Exists(filePath))
                    {
                        return false;
                    }

                    using (File.Open(filePath, FileMode.Open))
                    {
                    }

                    return false;
                }
                catch (IOException e)
                {
                    var errorCode = Marshal.GetHRForException(e) & ((1 << 16) - 1);

                    isLocked = errorCode == 32 || errorCode == 33;
                    condition = isLocked && retryTime > 0;
                    if (condition)
                    {
                        OperationStatus.CreateFromException(
                            "IsFileLocked: {0} IOException. number to try: {1}  ".FormatString(filePath, retryTime), 
                            e);

                        // we only wait if the file is locked. If the exception is of any other type, there's no point on keep trying. just return false and null;
                        retryTime--;
                        Thread.Sleep(1000);
                    }
                }
            }
            while (condition);

            return isLocked;
        }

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
        public List<string> GetAllFiles(
            string directory, 
            string endsWithList, 
            SearchOption searchOption = SearchOption.TopDirectoryOnly)
        {
            var endsList = new List<string> { endsWithList };

            return GetAllFiles(directory, endsList, searchOption);
        }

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
        public List<string> GetAllFiles(
            string directory, 
            List<string> endsWithList, 
            SearchOption searchOption = SearchOption.TopDirectoryOnly)
        {
            // http://stackoverflow.com/questions/163162/can-you-call-directory-getfiles-with-multiple-filters
            // http://msdn.microsoft.com/en-us/library/ms171890.aspx
            // http://msdn.microsoft.com/en-us/library/dd383571.aspx
            // http://stackoverflow.com/questions/10965165/order-and-enumerate-directory-listing-by-file-creation-date
            if (directory.IsEmpty())
            {
                directory = @".\";
            }

            var files = new List<string>();

            if (Directory.Exists(directory))
            {
                files =
                    Directory.EnumerateFiles(directory, "*", searchOption)
                        .Where(s => endsWithList.Any(s.EndsWith))
                        .ToList();
            }

            return files;
        }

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
        public OperationStatus DeleteFile(string filePath, int waitForUnlockTime = 0)
        {
            var opStatus = new OperationStatus { Status = true };
            if (File.Exists(filePath))
            {
                try
                {
                    if (!IsFileLocked(filePath, waitForUnlockTime))
                    {
                        File.Delete(filePath);
                    }
                }
                catch (Exception exp)
                {
                    return OperationStatus.CreateFromException("Error Delete File {0}".FormatString(filePath), exp);
                }
            }

            return opStatus;
        }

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
        public IEnumerable<FileInfo> GetFilesInfo(
            string path, 
            string searchPattern, 
            SearchOption searchOption = SearchOption.TopDirectoryOnly)
        {
            var searchPatterns = new List<string> { searchPattern };
            return GetFilesInfo(path, searchPatterns, searchOption);
        }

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
        public IEnumerable<FileInfo> GetFilesInfo(
            string path, 
            List<string> searchPatterns, 
            SearchOption searchOption = SearchOption.TopDirectoryOnly)
        {
            try
            {
                if (!Directory.Exists(path))
                {
                    return new List<FileInfo>();
                }

                var dir = new DirectoryInfo(path);
                var files = dir.EnumerateFiles("*", searchOption).Where(s => searchPatterns.Any(s.Name.EndsWith));
                return files;
            }
            catch (Exception exp)
            {
                Logger.Error("GetFilesInfo: Exception", exp);
            }

            return new List<FileInfo>();
        }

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
        public OperationStatus MoveFile(string source, string target, int waitForUnlockTime = 0)
        {
            var opStatus = new OperationStatus { Status = true };
            var srcDir = source.GetFolder();
            var srcFile = source.GetFileName();
            var destDir = target.GetFolder();
            var destFile = target.GetFileName();
            if (destFile.IsEmpty())
            {
                destFile = srcFile;
            }

            try
            {
                var sourceFile = Path.Combine(srcDir, srcFile);
                var destinationFile = Path.Combine(destDir, destFile);
                if (sourceFile == destinationFile)
                {
                    Logger.Debug(
                        "MoveFile: Same File no Need to move. src:{0} = dest:{1}".FormatString(
                            sourceFile, 
                            destinationFile));
                    return opStatus;
                }

                if (!File.Exists(sourceFile))
                {
                    opStatus.Status = false;
                    opStatus.Message = "Source File: {0} not exists.".FormatString(sourceFile);
                }

                var mvStatus = new OperationStatus { Status = true };
                if (File.Exists(destinationFile))
                {
                    mvStatus = MoveFile(destinationFile, destinationFile + ".bk", 10);
                }

                if (!Directory.Exists(destDir))
                {
                    Directory.CreateDirectory(destDir);
                }

                if (mvStatus.Status)
                {
                    if (!IsFileLocked(sourceFile, 10))
                    {
                        File.Move(sourceFile, destinationFile);
                    }
                    else
                    {
                        return
                            OperationStatus.CreateFromException(
                                "MoveFile: Error Moving File {0} to {1}".FormatString(sourceFile, target), 
                                new Exception("File is Locked"));
                    }
                }

                return opStatus;
            }
            catch (Exception exp)
            {
                return
                    OperationStatus.CreateFromException(
                        "MoveFile: Error Moving File {0} to {1}".FormatString(source, target), 
                        exp);
            }
        }
    }
}