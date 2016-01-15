namespace FsDashboard.Repository.Models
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
            this.AddRange(dbHealths);
        }

        public FsDbHealthStateList(params FsDbHealthState[] dbHealths)
        {
            this.AddRange(dbHealths);
        }
    }
}