#region

using System.Data.Entity;
using Foreshow.Helper.Status.Model;

#endregion

namespace Foreshow.Helper.Status.Repository
{
//    [DbConfigurationType(typeof (StatusDataConfiguration))]
    public class StatusDbContext : DbContext
    {
        public StatusDbContext()
            : base(StatusRepository.GetSqlConnectionString())
        {
            Database.SetInitializer<StatusDbContext>(null);
//            https://social.msdn.microsoft.com/Forums/en-US/dc5f5082-3fb8-45e6-b912-141235527f8a/invalid-object-name-dboedmmetadata-and-dbomigrationhistory?forum=adodotnetentityframework
//            http://stackoverflow.com/questions/27669850/setting-the-connection-string-of-a-dbcontext-in-my-repository-class-using-ninjec
        }

        public virtual DbSet<DataEntry> DataEntries { get; set; }
        public virtual DbSet<EventEntry> EventEntries { get; set; }
        public virtual DbSet<EventType> EventTypes { get; set; }
        public virtual DbSet<QualityType> QualityTypes { get; set; }
        public virtual DbSet<SeverityType> SeverityTypes { get; set; }
        public virtual DbSet<ActivityLoggerVersion> ActivityLoggerVersions { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DataEntry>()
                .Property(e => e.Value)
                .IsUnicode(false);

            modelBuilder.Entity<DataEntry>()
                .HasOptional<QualityType>(q => q.QualityType)
                .WithMany(d => d.DataEntries)
                .HasForeignKey(q => q.Quality);

            modelBuilder.Entity<DataEntry>()
                .Property(e => e.ItemPath)
                .IsUnicode(false);

            modelBuilder.Entity<DataEntry>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<DataEntry>()
                .Property(e => e.Area)
                .IsUnicode(false);

            modelBuilder.Entity<DataEntry>()
                .Property(e => e.ProfileName)
                .IsUnicode(false);

            modelBuilder.Entity<DataEntry>()
                .Property(e => e.DataSourceName)
                .IsUnicode(false);

            modelBuilder.Entity<EventEntry>()
                .Property(e => e.Message)
                .IsUnicode(false);

            modelBuilder.Entity<EventEntry>()
                .Property(e => e.Comment)
                .IsUnicode(false);

            modelBuilder.Entity<EventEntry>()
                .Property(e => e.ActorId)
                .IsUnicode(false);

            modelBuilder.Entity<EventEntry>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<EventEntry>()
                .Property(e => e.Area)
                .IsUnicode(false);

            modelBuilder.Entity<EventEntry>()
                .Property(e => e.ProfileName)
                .IsUnicode(false);

            modelBuilder.Entity<EventEntry>()
                .Property(e => e.DataSourceName)
                .IsUnicode(false);

            modelBuilder.Entity<EventEntry>()
                .Property(e => e.ItemPath)
                .IsUnicode(false);

            modelBuilder.Entity<EventType>()
                .Property(e => e.Event)
                .IsUnicode(false);

            modelBuilder.Entity<QualityType>()
                .Property(e => e.Quality)
                .IsUnicode(false);

            modelBuilder.Entity<SeverityType>()
                .Property(e => e.Severity)
                .IsUnicode(false);

            modelBuilder.Entity<ActivityLoggerVersion>()
                .Property(e => e.Version)
                .HasPrecision(18, 3);
        }
    }
}