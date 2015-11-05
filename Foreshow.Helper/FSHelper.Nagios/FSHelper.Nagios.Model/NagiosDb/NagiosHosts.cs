using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FSHelper.Nagios.Model
{
     [Table("nagios_hosts")]
    public class NagiosHosts
    {
         public NagiosHosts()
         {
             NagiosServices = new List<NagiosServices>();
         }
        [Key]
        [Column("host_id")]
        public int HostId { get; set; }
        [Column("host_object_id")]
        [ForeignKey("NagiosServices")]
        public int HostObjectId { get; set; }
        [Column("alias")]
        public string HostAlias { get; set; }
        [Column("display_name")]
        public string HostDisplayName { get; set; }
        [Column("address")]
        public string HostAddress { get; set; }

        public virtual ICollection<NagiosServices> NagiosServices { get; set; }
//
//        public virtual NagiosHostGroups NagiosHostGroups { get; set; }

    }
}
