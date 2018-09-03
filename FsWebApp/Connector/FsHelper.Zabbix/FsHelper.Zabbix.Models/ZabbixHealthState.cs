using System.Xml.Serialization;

namespace FsHelper.Zabbix.Models
{
    public enum ZabbixHealthState
    {
        [XmlEnum(Name = "OffLine")] OffLine = 10,

        /// The good.
        /// </summary>
        [XmlEnum(Name = "OnLine")] OnLine = 50,

        /// <summary>
        ///     The unknown.
        /// </summary>
        [XmlEnum(Name = "Unknown")] Unknown = 100
    }
}