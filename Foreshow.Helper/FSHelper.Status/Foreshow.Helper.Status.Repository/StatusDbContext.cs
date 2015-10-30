// --------------------------------------------------------------------------------------------------------------------
// <copyright file="StatusDbContext.cs" company="">
//   
// </copyright>
// <summary>
//   The status db context.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Status.Repository
{
    #region

    using System.Data.Entity;

    using Foreshow.Helper.Status.Model;

    #endregion

    // [DbConfigurationType(typeof (StatusDataConfiguration))]
    /// <summary>
    /// The status db context.
    /// </summary>
    public class StatusDbContext : DbContext
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="StatusDbContext"/> class.
        /// </summary>
        public StatusDbContext()
            : base(StatusRepository.GetSqlConnectionString())
        {
            Database.SetInitializer<StatusDbContext>(null);

            // https://social.msdn.microsoft.com/Forums/en-US/dc5f5082-3fb8-45e6-b912-141235527f8a/invalid-object-name-dboedmmetadata-and-dbomigrationhistory?forum=adodotnetentityframework
            // http://stackoverflow.com/questions/27669850/setting-the-connection-string-of-a-dbcontext-in-my-repository-class-using-ninjec
        }

        /// <summary>
        /// Gets or sets the data entries.
        /// </summary>
        public virtual DbSet<DataEntry> DataEntries { get; set; }

        /// <summary>
        /// Gets or sets the event entries.
        /// </summary>
        public virtual DbSet<EventEntry> EventEntries { get; set; }

        /// <summary>
        /// Gets or sets the event types.
        /// </summary>
        public virtual DbSet<EventType> EventTypes { get; set; }

        /// <summary>
        /// Gets or sets the quality types.
        /// </summary>
        public virtual DbSet<QualityType> QualityTypes { get; set; }

        /// <summary>
        /// Gets or sets the severity types.
        /// </summary>
        public virtual DbSet<SeverityType> SeverityTypes { get; set; }

        /// <summary>
        /// Gets or sets the activity logger versions.
        /// </summary>
        public virtual DbSet<ActivityLoggerVersion> ActivityLoggerVersions { get; set; }

        /// <summary>
        /// The on model creating.
        /// </summary>
        /// <param name="modelBuilder">
        /// The model builder.
        /// </param>
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DataEntry>().Property(e => e.Value).IsUnicode(false);

            modelBuilder.Entity<DataEntry>()
                .HasOptional<QualityType>(q => q.QualityType)
                .WithMany(d => d.DataEntries)
                .HasForeignKey(q => q.Quality);

            modelBuilder.Entity<DataEntry>().Property(e => e.ItemPath).IsUnicode(false);

            modelBuilder.Entity<DataEntry>().Property(e => e.Name).IsUnicode(false);

            modelBuilder.Entity<DataEntry>().Property(e => e.Area).IsUnicode(false);

            modelBuilder.Entity<DataEntry>().Property(e => e.ProfileName).IsUnicode(false);

            modelBuilder.Entity<DataEntry>().Property(e => e.DataSourceName).IsUnicode(false);

            modelBuilder.Entity<EventEntry>().Property(e => e.Message).IsUnicode(false);

            modelBuilder.Entity<EventEntry>().Property(e => e.Comment).IsUnicode(false);

            modelBuilder.Entity<EventEntry>().Property(e => e.ActorId).IsUnicode(false);

            modelBuilder.Entity<EventEntry>().Property(e => e.Name).IsUnicode(false);

            modelBuilder.Entity<EventEntry>().Property(e => e.Area).IsUnicode(false);

            modelBuilder.Entity<EventEntry>().Property(e => e.ProfileName).IsUnicode(false);

            modelBuilder.Entity<EventEntry>().Property(e => e.DataSourceName).IsUnicode(false);

            modelBuilder.Entity<EventEntry>().Property(e => e.ItemPath).IsUnicode(false);

            modelBuilder.Entity<EventType>().Property(e => e.Event).IsUnicode(false);

            modelBuilder.Entity<QualityType>().Property(e => e.Quality).IsUnicode(false);

            modelBuilder.Entity<SeverityType>().Property(e => e.Severity).IsUnicode(false);

            modelBuilder.Entity<ActivityLoggerVersion>().Property(e => e.Version).HasPrecision(18, 3);
        }
    }
}