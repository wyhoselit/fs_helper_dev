using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FsHelper.Zabbix.Models
{
    [Table("history_uint")]
    public class ZabbixDbHistoryUint
    {
        [Key]
        [Column("itemid",Order = 0)]
        public int ItemId { get; set; }

        [Key]
        [Column("clock",Order = 1)]
        public int Clock { get; set; }

        [Column("value")]
        public int Value { get; set; }

        [Column("ns")]
        public int Ns { get; set; }
    }

    /*
     * CREATE TABLE `history_uint` (
  `itemid` bigint(20) unsigned NOT NULL,
  `clock` int(11) NOT NULL DEFAULT '0',
  `value` bigint(20) unsigned NOT NULL DEFAULT '0',
  `ns` int(11) NOT NULL DEFAULT '0',
  KEY `history_uint_1` (`itemid`,`clock`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_bin;

     * 
     */
}