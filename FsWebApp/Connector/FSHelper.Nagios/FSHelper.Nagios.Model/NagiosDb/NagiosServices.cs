using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FSHelper.Nagios.Model
{
    #region

    

    #endregion

    [Table("nagios_services")]
    public class NagiosServices
    {
//        CREATE TABLE `nagios_services` (
//  `service_id` int(11) NOT NULL AUTO_INCREMENT,
//  `instance_id` smallint(6) NOT NULL DEFAULT '0',
//  `config_type` smallint(6) NOT NULL DEFAULT '0',
//  `host_object_id` int(11) NOT NULL DEFAULT '0',
//  `service_object_id` int(11) NOT NULL DEFAULT '0',
//  `display_name` varchar(64) CHARACTER SET latin1 NOT NULL DEFAULT '',
//  `importance` int(11) NOT NULL DEFAULT '0',
//  `check_command_object_id` int(11) NOT NULL DEFAULT '0',
//  `check_command_args` varchar(255) CHARACTER SET latin1 NOT NULL DEFAULT '',
//  `eventhandler_command_object_id` int(11) NOT NULL DEFAULT '0',
//  `eventhandler_command_args` varchar(255) CHARACTER SET latin1 NOT NULL DEFAULT '',
//  `notification_timeperiod_object_id` int(11) NOT NULL DEFAULT '0',
//  `check_timeperiod_object_id` int(11) NOT NULL DEFAULT '0',
//  `failure_prediction_options` varchar(64) CHARACTER SET latin1 NOT NULL DEFAULT '',
//  `check_interval` double NOT NULL DEFAULT '0',
//  `retry_interval` double NOT NULL DEFAULT '0',
//  `max_check_attempts` smallint(6) NOT NULL DEFAULT '0',
//  `first_notification_delay` double NOT NULL DEFAULT '0',
//  `notification_interval` double NOT NULL DEFAULT '0',
//  `notify_on_warning` smallint(6) NOT NULL DEFAULT '0',
//  `notify_on_unknown` smallint(6) NOT NULL DEFAULT '0',
//  `notify_on_critical` smallint(6) NOT NULL DEFAULT '0',
//  `notify_on_recovery` smallint(6) NOT NULL DEFAULT '0',
//  `notify_on_flapping` smallint(6) NOT NULL DEFAULT '0',
//  `notify_on_downtime` smallint(6) NOT NULL DEFAULT '0',
//  `stalk_on_ok` smallint(6) NOT NULL DEFAULT '0',
//  `stalk_on_warning` smallint(6) NOT NULL DEFAULT '0',
//  `stalk_on_unknown` smallint(6) NOT NULL DEFAULT '0',
//  `stalk_on_critical` smallint(6) NOT NULL DEFAULT '0',
//  `is_volatile` smallint(6) NOT NULL DEFAULT '0',
//  `flap_detection_enabled` smallint(6) NOT NULL DEFAULT '0',
//  `flap_detection_on_ok` smallint(6) NOT NULL DEFAULT '0',
//  `flap_detection_on_warning` smallint(6) NOT NULL DEFAULT '0',
//  `flap_detection_on_unknown` smallint(6) NOT NULL DEFAULT '0',
//  `flap_detection_on_critical` smallint(6) NOT NULL DEFAULT '0',
//  `low_flap_threshold` double NOT NULL DEFAULT '0',
//  `high_flap_threshold` double NOT NULL DEFAULT '0',
//  `process_performance_data` smallint(6) NOT NULL DEFAULT '0',
//  `freshness_checks_enabled` smallint(6) NOT NULL DEFAULT '0',
//  `freshness_threshold` smallint(6) NOT NULL DEFAULT '0',
//  `passive_checks_enabled` smallint(6) NOT NULL DEFAULT '0',
//  `event_handler_enabled` smallint(6) NOT NULL DEFAULT '0',
//  `active_checks_enabled` smallint(6) NOT NULL DEFAULT '0',
//  `retain_status_information` smallint(6) NOT NULL DEFAULT '0',
//  `retain_nonstatus_information` smallint(6) NOT NULL DEFAULT '0',
//  `notifications_enabled` smallint(6) NOT NULL DEFAULT '0',
//  `obsess_over_service` smallint(6) NOT NULL DEFAULT '0',
//  `failure_prediction_enabled` smallint(6) NOT NULL DEFAULT '0',
//  `notes` varchar(255) CHARACTER SET latin1 NOT NULL DEFAULT '',
//  `notes_url` varchar(255) CHARACTER SET latin1 NOT NULL DEFAULT '',
//  `action_url` varchar(255) CHARACTER SET latin1 NOT NULL DEFAULT '',
//  `icon_image` varchar(255) CHARACTER SET latin1 NOT NULL DEFAULT '',
//  `icon_image_alt` varchar(255) CHARACTER SET latin1 NOT NULL DEFAULT '',
//  PRIMARY KEY(`service_id`),
//  UNIQUE KEY `instance_id` (`instance_id`,`config_type`,`service_object_id`),
//  KEY `service_object_id` (`service_object_id`)
//) ENGINE=MyISAM AUTO_INCREMENT = 439643 DEFAULT CHARSET = utf8 COMMENT='Service definitions';

        [Key]
        [Column("service_id")]
        public int ServiceId { get; set; }

        [Column("instance_id")]
        public int InstanceId { get; set; }

        [Column("host_object_id")]
        public int HostObjectId { get; set; }

        [Column("service_object_id")]
        public int ServiceObjectId { get; set; }

        [Column("display_name")]
        public string ServiceDisplayName { get; set; }
    }
}