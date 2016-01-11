using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsDashboard.Model
{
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
