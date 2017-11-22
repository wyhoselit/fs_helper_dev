namespace FSHelper.Nagios.Model
{
    #region

    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    #endregion

    [Table("nagios_servicegroups")]
    public class NagiosServiceGroups
    {
        //        CREATE TABLE `nagios_servicegroups` (
        //  `servicegroup_id` int(11) NOT NULL AUTO_INCREMENT,
        //  `instance_id` smallint(6) NOT NULL DEFAULT '0',
        //  `config_type` smallint(6) NOT NULL DEFAULT '0',
        //  `servicegroup_object_id` int(11) NOT NULL DEFAULT '0',
        //  `alias` varchar(255) CHARACTER SET latin1 NOT NULL DEFAULT '',
        //  PRIMARY KEY(`servicegroup_id`),
        //  UNIQUE KEY `instance_id` (`instance_id`,`config_type`,`servicegroup_object_id`)
        //) ENGINE=MyISAM AUTO_INCREMENT = 632 DEFAULT CHARSET = utf8 COMMENT='Servicegroup definitions';

        [Key]
        [Column("servicegroup_id")]
        public int ServiceGroupId { get; set; }

        [Column("instance_id")]
        public int InstanceId { get; set; }

        [Column("config_type")]
        public int ConfigType { get; set; }

        [Column("servicegroup_object_id")]
        public int ServiceGroupObjectId { get; set; }

        [Column("alias")]
        public string ServiceGroupAlias { get; set; }
    }
}