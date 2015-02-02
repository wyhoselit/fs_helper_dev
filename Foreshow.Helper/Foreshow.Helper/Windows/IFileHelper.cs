using System.Collections.Generic;
using System.IO;
using Foreshow.Helper.Model;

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

        OperationStatus MoveFile(string source, string target);
    }
}