namespace FSHelper.Nagios.Model
{
    #region

    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    #endregion

    [Table("nagios_servicegroup_members")]
    public class NagiosServiceGroupMembers
    {
//        CREATE TABLE `nagios_servicegroup_members` (
//  `servicegroup_member_id` int(11) NOT NULL AUTO_INCREMENT,
//  `instance_id` smallint(6) NOT NULL DEFAULT '0',
//  `servicegroup_id` int(11) NOT NULL DEFAULT '0',
//  `service_object_id` int(11) NOT NULL DEFAULT '0',
//  PRIMARY KEY(`servicegroup_member_id`),
//  UNIQUE KEY `instance_id` (`servicegroup_id`,`service_object_id`)
//) ENGINE=MyISAM AUTO_INCREMENT = 60 DEFAULT CHARSET = utf8 COMMENT='Servicegroup members';

        [Key]
        [Column("servicegroup_member_id")]
        public int ServiceGroupMemberId { get; set; }

        [Column("servicegroup_id")]
        public int ServiceGroupId { get; set; }

        [Column("service_object_id")]
        public int ServiceObjectId { get; set; }

        [Column("instance_id")]
        public int InstanceId { get; set; }
    }
}