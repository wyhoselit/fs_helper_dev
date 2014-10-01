using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using Foreshow.Helper.Model.SCOM;

namespace Foreshow.Helper.SCOM
{
    public class FSSCOMDB : DbContext
    {
        public DbSet<HealthStateView> HealthStateViews { get; set; }
        public DbSet<AlertView> AlertViews { get; set; }
        public DbSet<PerformanceView> PerformanceViews { get; set; }
    }
}
