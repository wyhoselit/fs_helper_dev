using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FsHelper.Zabbix.Models
{
    [Table("history")]
    internal class ZabbixDbHistory
    {
        [Key]
        [Column("itemid")]
        public int ItemId { get; set; }

        [Key]
        [Column("clock")]
        public int Clock { get; set; }

        [Column("value")]
        public double Value { get; set; }

        [Column("ns")]
        public int Ns { get; set; }
    }

    /*
     * CREATE TABLE `history` (
  `itemid` bigint(20) unsigned NOT NULL,
  `clock` int(11) NOT NULL DEFAULT '0',
  `value` double(16,4) NOT NULL DEFAULT '0.0000',
  `ns` int(11) NOT NULL DEFAULT '0',
  KEY `history_1` (`itemid`,`clock`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_bin;

     * 
     */
}