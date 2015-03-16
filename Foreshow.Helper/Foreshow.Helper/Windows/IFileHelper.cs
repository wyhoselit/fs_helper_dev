#region

using System.Collections.Generic;
using System.IO;
using Foreshow.Helper.Model;

#endregion

namespace Foreshow.Helper.Windows
{
    public interface IFileHelper
    {
        List<string> GetAllFiles(string directory, List<string> endsWithList,
            SearchOption searchOption = SearchOption.TopDirectoryOnly);

        List<string> GetAllFiles(string directory, string endsWithList,
            SearchOption searchOption = SearchOption.TopDirectoryOnly);

        IEnumerable<FileInfo> GetFilesInfo(string path, string searchPattern,
            SearchOption searchOption = SearchOption.TopDirectoryOnly);

        IEnumerable<FileInfo> GetFilesInfo(string path, List<string> searchPatterns,
            SearchOption searchOption = SearchOption.TopDirectoryOnly);

        OperationStatus MoveFile(string source, string target, int waitForUnlockTime = 0);
        OperationStatus DeleteFile(string filePath, int waitForUnlockTime = 0);
        bool IsFileLocked(string filePath, int retryTime = 0);
        bool TryOpenRead(string path, int timeout, out FileStream file);
    }
}