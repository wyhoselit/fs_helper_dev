// --------------------------------------------------------------------------------------------------------------------
// <copyright file="NagiosDbContext.cs" company="">
//   
// </copyright>
// <summary>
//   The nagios db context.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System.Data.Common;
using System.Data.Entity;
using Foreshow.Helper.Repository.Model;
using FSHelper.Nagios.Model;
using MySql.Data.Entity;

namespace FSHelper.Nagios.Repository
{
    #region

    

    #endregion

    /// <summary>
    ///     The nagios db context.
    ///     http://stackoverflow.com/questions/26361592/same-application-different-databases-entity-framework-6-x-mysql-sql-server
    /// </summary>
    [DbConfigurationType(typeof (MultipleDbConfiguration))]
    public class NagiosDbContext : DbContext
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="NagiosDbContext" /> class.
        /// </summary>
        public NagiosDbContext()
            : base(
                new MySqlConnectionFactory().CreateConnection("")
                , true)
        {
            Configuration.LazyLoadingEnabled = false;
            Database.CommandTimeout = 5*60; //value in sec
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="NagiosDbContext" /> class.
        /// </summary>
        /// <param name="existingConnection">
        ///     The existing connection.
        /// </param>
        /// <param name="contextOwnsConnection">
        ///     The context owns connection.
        /// </param>
        public NagiosDbContext(DbConnection existingConnection, bool contextOwnsConnection)
            : base(existingConnection, contextOwnsConnection)
        {
            // DbConfiguration.SetConfiguration(new MySqlEFConfiguration());
            Configuration.LazyLoadingEnabled = false;
        }

        /// <summary>
        ///     Gets or sets the nagios services.
        /// </summary>
        public DbSet<NagiosServices> NagiosServices { get; set; }

        /// <summary>
        ///     Gets or sets the nagious service status.
        /// </summary>
        public DbSet<NagiosServiceStatus> NagiousServiceStatus { get; set; }

        /// <summary>
        ///     Gets or sets the nagios hosts.
        /// </summary>
        public DbSet<NagiosHosts> NagiosHosts { get; set; }

        /// <summary>
        ///     Gets or sets the nagios hostgroup members.
        /// </summary>
        public DbSet<NagiosHostgroupMembers> NagiosHostgroupMembers { get; set; }

        /// <summary>
        ///     Gets or sets the nagios host groups.
        /// </summary>
        public DbSet<NagiosHostGroups> NagiosHostGroups { get; set; }


        public DbSet<NagiosServiceGroupMembers> NagiosServiceGroupMembers { get; set; }

        public DbSet<NagiosServiceGroups> NagiosServiceGroups { get; set; }

        /// <summary>
        ///     The on model creating.
        /// </summary>
        /// <param name="modelBuilder">
        ///     The model builder.
        /// </param>
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            Database.SetInitializer<NagiosDbContext>(null);

            // one to many
            // modelBuilder.Entity<NagiosHosts>()
            // .HasMany(m => m.NagiosServices)
            // .WithOptional()
            // .HasForeignKey(m => m.host_object_id)
            // .WillCascadeOnDelete(false);
            // modelBuilder.Entity<NagiosServices>()
            // .HasRequired(s => s.NagiosHosts)
            // .WithOptional()
            // .Map(m => m.MapKey("host_object_id"));

            // modelBuilder.Entity<NagiosServices>()
            // .HasOptional(s => s.NagiosHosts)
            // .WithMany(s => s.NagiosServices)
            // .Map(m => m.MapKey("HostObjectId"));

            // modelBuilder.Entity<NagiosHosts>()
            // .HasMany<NagiosServices>(s => s.NagiosServices)
            // .WithRequired(s => s.NagiosHosts)
            // .Map(s => s.MapKey("HostObjectId"));

            // modelBuilder.Entity<NagiosServices>()
            // .HasOptional(s => s.NagiosServiceStatus);

            // modelBuilder.Entity<NagiosHostGroups>()
            // .HasMany(h => h.NagiosHosts)
            // .WithMany()
            // .Map(m =>
            // m.ToTable("nagios_hostgroup_members")
            // .MapRightKey("hostgroup_id")
            // .MapLeftKey("host_object_id")
            // );
            // ;
        }
    }
}