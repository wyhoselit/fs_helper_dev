using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper.FET.Model;

namespace Foreshow.Helper.FET
{
    public interface IFetSocketCountRepository
    {
        //http://stackoverflow.com/questions/2302220/extract-method-to-already-existing-interface-with-resharper
        //Ctrl+Shift+R to access the refactoring menu then choose Pull Members Up...
        FetSocketCounts GetAllFetSocketCounts();
        FetSocketCounts GetAllFetSocketCounts(FetSocketCountFilter filter);
        void UpdateRawLog();
        string CleanLogFolder();
    }
}
