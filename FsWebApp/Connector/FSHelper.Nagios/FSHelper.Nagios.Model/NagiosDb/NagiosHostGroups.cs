namespace FSHelper.Nagios.Model
{
    #region

    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    #endregion

    [Table("nagios_hostgroups")]
    public class NagiosHostGroups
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
    }
}