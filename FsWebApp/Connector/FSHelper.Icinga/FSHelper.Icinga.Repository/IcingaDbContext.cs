// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IcingaDbContext.cs" company="">
//   
// </copyright>
// <summary>
//   The Icinga db context.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System.Data.Common;
using System.Data.Entity;
using Foreshow.Helper.Repository.Model;
using FSHelper.Icinga.Model;
using MySql.Data.Entity;

namespace FSHelper.Icinga.Repository
{

    #region

    #endregion

    /// <summary>
    ///     The icinga db context.
    ///     http://stackoverflow.com/questions/26361592/same-application-different-databases-entity-framework-6-x-mysql-sql-server
    /// </summary>
    [DbConfigurationType(typeof (MultipleDbConfiguration))]
    public class IcingaDbContext : DbContext
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="IcingaDbContext" /> class.
        /// </summary>
        public IcingaDbContext()
            : base(
                new MySqlConnectionFactory().CreateConnection("")
                , true)
        {
            Configuration.LazyLoadingEnabled = false;
            Database.CommandTimeout = 5*60; //value in sec
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="IcingaDbContext" /> class.
        /// </summary>
        /// <param name="existingConnection">
        ///     The existing connection.
        /// </param>
        /// <param name="contextOwnsConnection">
        ///     The context owns connection.
        /// </param>
        public IcingaDbContext(DbConnection existingConnection, bool contextOwnsConnection)
            : base(existingConnection, contextOwnsConnection)
        {
            // DbConfiguration.SetConfiguration(new MySqlEFConfiguration());
            Configuration.LazyLoadingEnabled = false;
        }

        /// <summary>
        ///     Gets or sets the icinga services.
        /// </summary>
        public DbSet<IcingaServices> IcingaServices { get; set; }

        /// <summary>
        ///     Gets or sets the nagious service status.
        /// </summary>
        public DbSet<IcingaServiceStatus> NagiousServiceStatus { get; set; }

        /// <summary>
        ///     Gets or sets the Icinga hosts.
        /// </summary>
        public DbSet<IcingaHosts> IcingaHosts { get; set; }

        /// <summary>
        ///     Gets or sets the Icinga hostgroup members.
        /// </summary>
        public DbSet<IcingaHostgroupMembers> IcingaHostgroupMembers { get; set; }

        /// <summary>
        ///     Gets or sets the Icinga host groups.
        /// </summary>
        public DbSet<IcingaHostGroups> IcingaHostGroups { get; set; }

        public DbSet<IcingaServiceGroupMembers> IcingaServiceGroupMembers { get; set; }
        public DbSet<IcingaServiceGroups> IcingaServiceGroups { get; set; }

        /// <summary>
        ///     The on model creating.
        /// </summary>
        /// <param name="modelBuilder">
        ///     The model builder.
        /// </param>
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            Database.SetInitializer<IcingaDbContext>(null);

            // one to many
            // modelBuilder.Entity<IcingaHosts>()
            // .HasMany(m => m.IcingaServices)
            // .WithOptional()
            // .HasForeignKey(m => m.host_object_id)
            // .WillCascadeOnDelete(false);
            // modelBuilder.Entity<IcingaServices>()
            // .HasRequired(s => s.IcingaHosts)
            // .WithOptional()
            // .Map(m => m.MapKey("host_object_id"));

            // modelBuilder.Entity<IcingaServices>()
            // .HasOptional(s => s.IcingaHosts)
            // .WithMany(s => s.IcingaServices)
            // .Map(m => m.MapKey("HostObjectId"));

            // modelBuilder.Entity<IcingaHosts>()
            // .HasMany<IcingaServices>(s => s.IcingaServices)
            // .WithRequired(s => s.IcingaHosts)
            // .Map(s => s.MapKey("HostObjectId"));

            // modelBuilder.Entity<IcingaServices>()
            // .HasOptional(s => s.IcingaServiceStatus);

            // modelBuilder.Entity<IcingaHostGroups>()
            // .HasMany(h => h.IcingaHosts)
            // .WithMany()
            // .Map(m =>
            // m.ToTable("Icinga_hostgroup_members")
            // .MapRightKey("hostgroup_id")
            // .MapLeftKey("host_object_id")
            // );
            // ;
        }
    }
}