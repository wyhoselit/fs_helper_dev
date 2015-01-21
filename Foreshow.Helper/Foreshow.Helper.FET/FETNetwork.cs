using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using Foreshow.Helper.FET.Model;

namespace Foreshow.Helper.FET
{
    public class FETNetwork : DbContext
    {
        [ThreadStatic] protected static FETNetwork _current;

        public static FETNetwork Current()
        {
            if (_current.IsNull()) _current = new FETNetwork();
            return _current;
        }

        public DbSet<TrafficNode> TrafficeNotes { get; set; }
        public DbSet<TrafficNodeData> TrafficeNodeDatas { get; set; }
    }
}
