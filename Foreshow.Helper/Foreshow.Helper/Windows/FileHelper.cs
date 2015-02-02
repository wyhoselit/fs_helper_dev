using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Foreshow.Helper.Model;

namespace Foreshow.Helper.Windows
{
    public class FileHelper : IFileHelper
    {
        public List<string> GetAllFiles(string directory, string endsWithList,
            SearchOption searchOption = SearchOption.TopDirectoryOnly)
        {
            var endsList = new List<string> {endsWithList};

            return GetAllFiles(directory, endsList, searchOption);
        }

        public List<string> GetAllFiles(string directory, List<string> endsWithList,
            SearchOption searchOption = SearchOption.TopDirectoryOnly)
        {
            //http://stackoverflow.com/questions/163162/can-you-call-directory-getfiles-with-multiple-filters
            //http://msdn.microsoft.com/en-us/library/ms171890.aspx
            //http://msdn.microsoft.com/en-us/library/dd383571.aspx
            //http://stackoverflow.com/questions/10965165/order-and-enumerate-directory-listing-by-file-creation-date
            if (directory.IsEmpty()) directory = @".\";

            var files = new List<string>();
            if (Directory.Exists(directory))
            {
                files = Directory.EnumerateFiles(directory, "*", searchOption)
                    .Where(s => endsWithList.Any(s.EndsWith))
                    .ToList();
            }

            return files;
        }

        public IEnumerable<FileInfo> GetFilesInfo(string path, string searchPattern,
            SearchOption searchOption = SearchOption.TopDirectoryOnly)
        {
            var searchpatterns = new List<string> {searchPattern};
            return GetFilesInfo(path, searchpatterns, searchOption);
        }

        public IEnumerable<FileInfo> GetFilesInfo(string path, List<string> searchPatterns,
            SearchOption searchOption = SearchOption.TopDirectoryOnly)
        {
            var dir = new DirectoryInfo(path);
            IEnumerable<FileInfo> files = dir.EnumerateFiles("*", searchOption)
                .Where(s => searchPatterns.Any(s.Name.EndsWith));
            return files;
        }

        public OperationStatus MoveFile(string source, string target)
        {
            var opStatus = new OperationStatus {Status = true};
            string srcDir = source.GetFolder();
            string srcFile = source.GetFileName();
            string destDir = target.GetFolder();
            string destFile = target.GetFileName();
            if (destFile.IsEmpty()) destFile = srcFile;

            try
            {
                string sourceFile = Path.Combine(srcDir, srcFile);
                string destinationFile = Path.Combine(destDir, destFile);

                if (!File.Exists(sourceFile))
                {
                    opStatus.Status = false;
                    opStatus.Message = "Source File: {0} not exists.".FormatString(sourceFile);
                }

                if (File.Exists(destinationFile))
                {
                    File.Delete(destinationFile);
                }

                if (!Directory.Exists(destDir))
                {
                    Directory.CreateDirectory(destDir);
                }

                File.Move(sourceFile, destinationFile);

                return opStatus;
            }
            catch (Exception exp)
            {
                return OperationStatus.CreateFromException("Error Moving File {0} to {1}".FormatString(source, target),
                    exp);
            }
        }
    }
}