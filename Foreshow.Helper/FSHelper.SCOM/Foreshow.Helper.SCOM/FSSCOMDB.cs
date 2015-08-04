using System.Data.Entity;
using Foreshow.Helper.Model.SCOM;

namespace Foreshow.Helper.SCOM
{
    public class FSSCOMDB : DbContext
    {
        public DbSet<HealthStateView> HealthStateViews { get; set; }

        public DbSet<AlertView> AlertViews { get; set; }

        public DbSet<PerformanceView> PerformanceViews { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            //normalize Map to Table
            modelBuilder.Entity<HealthStateView>().ToTable("SCOMHealthState");
            modelBuilder.Entity<AlertView>().ToTable("SCOMAlert");
            modelBuilder.Entity<PerformanceView>().ToTable("SCOMPerformance");

            //Define Relationship
        }

        //Call Procedure()
        /*
        public int CallProcedure()
        {
            return Database.ExecuteSqlCommand("Procedure");
        }
         */
    }
}