namespace FSHelper.Nagios.Model
{
    #region

    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    #endregion

    [Table("nagios_hosts")]
    public class NagiosHosts
    {
        [Key]
        [Column("host_id")]
        public int HostId { get; set; }

        [Column("host_object_id")]
        public int HostObjectId { get; set; }

        [Column("alias")]
        public string HostAlias { get; set; }

        [Column("display_name")]
        public string HostDisplayName { get; set; }

        [Column("address")]
        public string HostAddress { get; set; }
    }
}