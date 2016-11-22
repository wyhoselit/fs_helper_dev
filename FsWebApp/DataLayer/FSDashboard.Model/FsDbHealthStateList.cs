using System;
using System.Collections.Generic;

namespace FsDashboard.Model
{
    #region

    

    #endregion

    [Serializable]
    public class FsDbHealthStateList : List<FsDbHealthState>
    {
        public FsDbHealthStateList()
        {
        }

        public FsDbHealthStateList(IEnumerable<FsDbHealthState> data)
        {
            AddRange(data);
        }

        public FsDbHealthStateList(params FsDbHealthState[] data)
        {
            AddRange(data);
        }
    }
}