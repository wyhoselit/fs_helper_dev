using System;

namespace FsDashboard.Model
{
    #region

    using System.Collections.Generic;

    #endregion

    [Serializable]
    public class FsDbHealthStateList : List<FsDbHealthState>
    {
        public FsDbHealthStateList()
        {
        }

        public FsDbHealthStateList(IEnumerable<FsDbHealthState> dbHealths)
        {
            this.AddRange(dbHealths);
        }

        public FsDbHealthStateList(params FsDbHealthState[] dbHealths)
        {
            this.AddRange(dbHealths);
        }
    }
}