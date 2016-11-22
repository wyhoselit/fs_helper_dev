using System;
using System.Collections.Generic;

namespace FsDashboard.Model
{
    [Serializable]
    public class FsDbAlertList : List<FsDbAlert>
    {
        public FsDbAlertList()
        {
        }

        public FsDbAlertList(IEnumerable<FsDbAlert> data)
        {
            AddRange(data);
        }

        public FsDbAlertList(params FsDbAlert[] data)
        {
            AddRange(data);
        }
    }
}