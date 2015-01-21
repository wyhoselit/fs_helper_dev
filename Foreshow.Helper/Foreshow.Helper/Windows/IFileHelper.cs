using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Foreshow.Helper.Model;

namespace Foreshow.Helper.Windows
{
    public interface  IFileHelper
    {
        List<string> GetAllFiles(string directory, List<string> endsWithList);
        OperationStatus MoveFile(string source, string target);
    }
}
