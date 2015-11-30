using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.Entity;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using FSHelper.Nagios.Model;
using MySql.Data.Entity;

namespace FSHelper.Nagios.Repository
{
    [DbConfigurationType(typeof(MySqlEFConfiguration))]
    public class NagiosDbContext : DbContext
    {
        public NagiosDbContext()
            : base(NagiosRepository.GetSqlConnectionString())
        {
            this.Configuration.LazyLoadingEnabled = false;
        }
        public NagiosDbContext(DbConnection existingConnection, bool contextOwnsConnection)
            : base(existingConnection, contextOwnsConnection)
        {
            
        }

        public DbSet<NagiosServices> NagiosServices { get; set; }
        public DbSet<NagiosServiceStatus> NagiousServiceStatus { get; set; }
        public DbSet<NagiosHosts> NagiosHosts { get; set; }
        public DbSet<NagiosHostgroupMembers> NagiosHostgroupMembers { get; set; }
        public DbSet<NagiosHostGroups> NagiosHostGroups { get; set; }
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
                        Database.SetInitializer<NagiosDbContext>(null);
            //one to many
//                        modelBuilder.Entity<NagiosHosts>()
//                                .HasMany(m => m.NagiosServices)
//                                .WithOptional()
//                                .HasForeignKey(m => m.host_object_id)
//                                .WillCascadeOnDelete(false);
//            modelBuilder.Entity<NagiosServices>()
//                    .HasRequired(s => s.NagiosHosts)
//                    .WithOptional()
//                    .Map(m => m.MapKey("host_object_id"));

//            modelBuilder.Entity<NagiosServices>()
//                .HasOptional(s => s.NagiosHosts)
//                .WithMany(s => s.NagiosServices)
//                .Map(m => m.MapKey("HostObjectId"));

//            modelBuilder.Entity<NagiosHosts>()
//                .HasMany<NagiosServices>(s => s.NagiosServices)
//                .WithRequired(s => s.NagiosHosts)
//                .Map(s => s.MapKey("HostObjectId"));

//            modelBuilder.Entity<NagiosServices>()
//                .HasOptional(s => s.NagiosServiceStatus);

//            modelBuilder.Entity<NagiosHostGroups>()
//                .HasMany(h => h.NagiosHosts)
//                .WithMany()
//                .Map(m =>
//                    m.ToTable("nagios_hostgroup_members")
//                    .MapRightKey("hostgroup_id")
//                    .MapLeftKey("host_object_id")
//                );
//                ;


        }
    }
}
