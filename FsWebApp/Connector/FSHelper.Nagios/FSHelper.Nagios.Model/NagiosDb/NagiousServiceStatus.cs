namespace FSHelper.Nagios.Model
{
    #region

    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    #endregion

    [Table("nagios_servicestatus")]
    public class NagiosServiceStatus
    {
//        CREATE TABLE `nagios_servicestatus` (
//  `servicestatus_id` int(11) NOT NULL AUTO_INCREMENT,
//  `instance_id` smallint(6) NOT NULL DEFAULT '0',
//  `service_object_id` int(11) NOT NULL DEFAULT '0',
//  `status_update_time` datetime NOT NULL DEFAULT '0000-00-00 00:00:00',
//  `output` varchar(255) CHARACTER SET latin1 NOT NULL DEFAULT '',
//  `long_output` text NOT NULL,
//  `perfdata` text CHARACTER SET latin1 NOT NULL,
//  `current_state` smallint(6) NOT NULL DEFAULT '0',
//  `has_been_checked` smallint(6) NOT NULL DEFAULT '0',
//  `should_be_scheduled` smallint(6) NOT NULL DEFAULT '0',
//  `current_check_attempt` smallint(6) NOT NULL DEFAULT '0',
//  `max_check_attempts` smallint(6) NOT NULL DEFAULT '0',
//  `last_check` datetime NOT NULL DEFAULT '0000-00-00 00:00:00',
//  `next_check` datetime NOT NULL DEFAULT '0000-00-00 00:00:00',
//  `check_type` smallint(6) NOT NULL DEFAULT '0',
//  `last_state_change` datetime NOT NULL DEFAULT '0000-00-00 00:00:00',
//  `last_hard_state_change` datetime NOT NULL DEFAULT '0000-00-00 00:00:00',
//  `last_hard_state` smallint(6) NOT NULL DEFAULT '0',
//  `last_time_ok` datetime NOT NULL DEFAULT '0000-00-00 00:00:00',
//  `last_time_warning` datetime NOT NULL DEFAULT '0000-00-00 00:00:00',
//  `last_time_unknown` datetime NOT NULL DEFAULT '0000-00-00 00:00:00',
//  `last_time_critical` datetime NOT NULL DEFAULT '0000-00-00 00:00:00',
//  `state_type` smallint(6) NOT NULL DEFAULT '0',
//  `last_notification` datetime NOT NULL DEFAULT '0000-00-00 00:00:00',
//  `next_notification` datetime NOT NULL DEFAULT '0000-00-00 00:00:00',
//  `no_more_notifications` smallint(6) NOT NULL DEFAULT '0',
//  `notifications_enabled` smallint(6) NOT NULL DEFAULT '0',
//  `problem_has_been_acknowledged` smallint(6) NOT NULL DEFAULT '0',
//  `acknowledgement_type` smallint(6) NOT NULL DEFAULT '0',
//  `current_notification_number` smallint(6) NOT NULL DEFAULT '0',
//  `passive_checks_enabled` smallint(6) NOT NULL DEFAULT '0',
//  `active_checks_enabled` smallint(6) NOT NULL DEFAULT '0',
//  `event_handler_enabled` smallint(6) NOT NULL DEFAULT '0',
//  `flap_detection_enabled` smallint(6) NOT NULL DEFAULT '0',
//  `is_flapping` smallint(6) NOT NULL DEFAULT '0',
//  `percent_state_change` double NOT NULL DEFAULT '0',
//  `latency` double NOT NULL DEFAULT '0',
//  `execution_time` double NOT NULL DEFAULT '0',
//  `scheduled_downtime_depth` smallint(6) NOT NULL DEFAULT '0',
//  `failure_prediction_enabled` smallint(6) NOT NULL DEFAULT '0',
//  `process_performance_data` smallint(6) NOT NULL DEFAULT '0',
//  `obsess_over_service` smallint(6) NOT NULL DEFAULT '0',
//  `modified_service_attributes` int(11) NOT NULL DEFAULT '0',
//  `event_handler` varchar(255) CHARACTER SET latin1 NOT NULL DEFAULT '',
//  `check_command` varchar(255) CHARACTER SET latin1 NOT NULL DEFAULT '',
//  `normal_check_interval` double NOT NULL DEFAULT '0',
//  `retry_check_interval` double NOT NULL DEFAULT '0',
//  `check_timeperiod_object_id` int(11) NOT NULL DEFAULT '0',
//  PRIMARY KEY(`servicestatus_id`),
//  UNIQUE KEY `object_id` (`service_object_id`),
//  KEY `instance_id` (`instance_id`),
//  KEY `status_update_time` (`status_update_time`),
//  KEY `current_state` (`current_state`),
//  KEY `check_type` (`check_type`),
//  KEY `state_type` (`state_type`),
//  KEY `last_state_change` (`last_state_change`),
//  KEY `notifications_enabled` (`notifications_enabled`),
//  KEY `problem_has_been_acknowledged` (`problem_has_been_acknowledged`),
//  KEY `active_checks_enabled` (`active_checks_enabled`),
//  KEY `passive_checks_enabled` (`passive_checks_enabled`),
//  KEY `event_handler_enabled` (`event_handler_enabled`),
//  KEY `flap_detection_enabled` (`flap_detection_enabled`),
//  KEY `is_flapping` (`is_flapping`),
//  KEY `percent_state_change` (`percent_state_change`),
//  KEY `latency` (`latency`),
//  KEY `execution_time` (`execution_time`),
//  KEY `scheduled_downtime_depth` (`scheduled_downtime_depth`)
//) ENGINE=MyISAM AUTO_INCREMENT = 439643 DEFAULT CHARSET = utf8 COMMENT='Current service status information';

        [Key]
        [Column("servicestatus_id")]
        public int ServiceStatusId { get; set; }
        [Column("instance_id")]
        public int InstanceId { get; set; }

        [Column("service_object_id")]
        public int ServiceObjectId { get; set; }

        [Column("status_update_time")]
        public DateTime StatusUpdateTime { get; set; }

        [Column("output")]
        public string Output { get; set; }

        [Column("long_output")]
        public string LongOutput { get; set; }

        [Column("perfdata")]
        public string Perfdata { get; set; }

        [Column("current_state")]
        public int CurrentState { get; set; }

        [Column("last_state_change")]
        public DateTime LastStateChange { get; set; }
    }
}