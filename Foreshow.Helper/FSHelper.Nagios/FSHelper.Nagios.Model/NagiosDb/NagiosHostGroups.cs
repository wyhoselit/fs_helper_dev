using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FSHelper.Nagios.Model
{
     [Table("nagios_hostgroups")]
   public  class NagiosHostGroups
    {
         [Key]
         [Column("hostgroup_id")]
         public int HostgroupId { get; set; }
         [Column("instance_id")]
         public int InstanceId { get; set; }
         [Column("hostgroup_object_id")]
         public int HostgroupObjectId { get; set; }
         [Column("alias")]
         public string GroupAlias { get; set; }
//         public virtual ICollection<NagiosHosts> NagiosHosts { get; set; } 
    }
}
