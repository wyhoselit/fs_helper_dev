using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FSHelper.Nagios.Model
{

    [Table("nagios_hostgroup_members")]
    public class NagiosHostgroupMembers
    {

        [Key]
        [Column("hostgroup_member_id")]
        public int HostgroupMemberId { get; set; }
        [Column("hostgroup_id")]
        public int HostGroupId { get; set; }
        [Column("host_object_id")]
        public int HostObjectId { get; set; }
        [Column("instance_id")]
        public int InstanceId { get; set; }
//
//        public virtual NagiosHostGroups NagiosHostGroups { get; set; }
//        public virtual NagiosHosts NagiosHosts { get; set; }
    }
}
