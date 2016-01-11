namespace FsDashboard.Model
{
    #region

    using System.Collections.Generic;

    #endregion

    public class FsDbHealthStateList : List<FsDbHealthState>
    {
        public FsDbHealthStateList()
        {
        }

        public FsDbHealthStateList(IEnumerable<FsDbHealthState> dbHealths)
        {
            AddRange(dbHealths);
        }

        public FsDbHealthStateList(params FsDbHealthState[] dbHealths)
        {
            AddRange(dbHealths);
        }
    }
}