namespace FSHelper.Nagios.Model
{
    #region

    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    #endregion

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
    }
}