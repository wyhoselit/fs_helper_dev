namespace FSHelper.Nagios.Model
{
    #region

    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    #endregion

    [Table("nagios_hostgroups")]
    public class NagiosHostGroups
    {
//        CREATE TABLE `nagios_hostgroups` (
//  `hostgroup_id` int(11) NOT NULL AUTO_INCREMENT,
//  `instance_id` smallint(6) NOT NULL DEFAULT '0',
//  `config_type` smallint(6) NOT NULL DEFAULT '0',
//  `hostgroup_object_id` int(11) NOT NULL DEFAULT '0',
//  `alias` varchar(255) CHARACTER SET latin1 NOT NULL DEFAULT '',
//  PRIMARY KEY(`hostgroup_id`),
//  UNIQUE KEY `instance_id` (`instance_id`,`hostgroup_object_id`)
//) ENGINE=MyISAM AUTO_INCREMENT = 13809 DEFAULT CHARSET = utf8 COMMENT='Hostgroup definitions';

        [Key]
        [Column("hostgroup_id")]
        public int HostGroupId { get; set; }

        [Column("instance_id")]
        public int InstanceId { get; set; }

        [Column("hostgroup_object_id")]
        public int HostGroupObjectId { get; set; }

        [Column("alias")]
        public string GroupAlias { get; set; }
    }
}