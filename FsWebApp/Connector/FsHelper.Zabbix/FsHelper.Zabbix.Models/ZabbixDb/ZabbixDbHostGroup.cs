using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FsHelper.Zabbix.Models
{
    [Table("hstgrp")]
    public class ZabbixDbHostGroup
    {
        [Key]
        [Column("groupid")]
        public int GroupId { get; set; }

        [Column("internal")]
        public int GroupInternal { get; set; }

        [Column("name")]
        public string GroupName { get; set; }

        [Column("flags")]
        public int GroupFlags { get; set; }
    }

    /*
     * 
     * CREATE TABLE `hstgrp` (
  `groupid` bigint(20) unsigned NOT NULL,
  `name` varchar(255) COLLATE utf8_bin NOT NULL DEFAULT '',
  `internal` int(11) NOT NULL DEFAULT '0',
  `flags` int(11) NOT NULL DEFAULT '0',
  PRIMARY KEY (`groupid`),
  KEY `hstgrp_1` (`name`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_bin;

     */
}