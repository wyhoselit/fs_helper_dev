using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using Foreshow.Helper.FET.Model;

namespace Foreshow.Helper.FET
{
    public class TrafficRepository : DbContext
    {
        public DbSet<TrafficNode> TrafficeNotes { get; set; }
        public DbSet<TrafficNodeData> TrafficeNodeDatas { get; set; }
    }
}
