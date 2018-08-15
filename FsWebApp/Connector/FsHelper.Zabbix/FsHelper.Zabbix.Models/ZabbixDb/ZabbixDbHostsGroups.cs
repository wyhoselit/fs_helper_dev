using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FsHelper.Zabbix.Models
{
    [Table("hosts_groups")]
    public class ZabbixDbHostsGroups
    {
        [Key]
        [Column("hostgroupid")]
        public int HostGroupId { get; set; }

        [Column("hostid")]
        public int HostId { get; set; }

        [Column("groupid")]
        public int GroupId { get; set; }
    }

    /*
         * CREATE TABLE `hosts_groups` (
      `hostgroupid` bigint(20) unsigned NOT NULL,
      `hostid` bigint(20) unsigned NOT NULL,
      `groupid` bigint(20) unsigned NOT NULL,
      PRIMARY KEY (`hostgroupid`),
      UNIQUE KEY `hosts_groups_1` (`hostid`,`groupid`),
      KEY `hosts_groups_2` (`groupid`),
      CONSTRAINT `c_hosts_groups_1` FOREIGN KEY (`hostid`) REFERENCES `hosts` (`hostid`) ON DELETE CASCADE,
      CONSTRAINT `c_hosts_groups_2` FOREIGN KEY (`groupid`) REFERENCES `hstgrp` (`groupid`) ON DELETE CASCADE
    ) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_bin;

         * 
         */
}