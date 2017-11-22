namespace FSHelper.Nagios.Model
{
    #region

    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    #endregion

    [Table("nagios_hostgroup_members")]
    public class NagiosHostgroupMembers
    {
//        CREATE TABLE `nagios_hostgroup_members` (
//  `hostgroup_member_id` int(11) NOT NULL AUTO_INCREMENT,
//  `instance_id` smallint(6) NOT NULL DEFAULT '0',
//  `hostgroup_id` int(11) NOT NULL DEFAULT '0',
//  `host_object_id` int(11) NOT NULL DEFAULT '0',
//  PRIMARY KEY(`hostgroup_member_id`),
//  UNIQUE KEY `instance_id` (`hostgroup_id`,`host_object_id`)
//) ENGINE=MyISAM AUTO_INCREMENT = 34793 DEFAULT CHARSET = utf8 COMMENT='Hostgroup members';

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