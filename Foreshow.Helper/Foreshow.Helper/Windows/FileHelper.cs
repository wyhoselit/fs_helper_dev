using Foreshow.Helper.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Foreshow.Helper.Windows
{
    public class FileHelper : IFileHelper
    {
        public List<string> GetAllFiles(string directory, List<string> endsWithList)
        {
            //http://stackoverflow.com/questions/163162/can-you-call-directory-getfiles-with-multiple-filters
            //http://msdn.microsoft.com/en-us/library/ms171890.aspx
            //http://msdn.microsoft.com/en-us/library/dd383571.aspx

            if (directory.IsEmpty()) directory = @".\";

            List<string> files = new List<string>();
            if (Directory.Exists(directory))
            {
                files = Directory.EnumerateFiles(directory, "*", SearchOption.AllDirectories)
                .Where(s => endsWithList.Any(s.EndsWith)).ToList();
            }

            return files;
        }

        public OperationStatus MoveFile(string source, string target)
        {
            var opStatus = new OperationStatus { Status = true };
            var srcDir = source.GetFolder();
            var srcFile = source.GetFileName();
            var destDir = target.GetFolder();
            var destFile = target.GetFileName();
             if(destFile.IsEmpty() )   destFile = srcFile ;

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
                return OperationStatus.CreateFromException("Error Moving File {0} to {1}".FormatString(source, target), exp);
            }
        }
    }
}