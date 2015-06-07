#region

using System.Collections.Generic;
using Foreshow.Helper.FET.Model;

#endregion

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
        List<FetSocketCountGroupView> GetInitialColGroup();
        List<FetSocketCountGroupView> GetInitialColGroup(FetSocketCountFilter filter);
    }
}