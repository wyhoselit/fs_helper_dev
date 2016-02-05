namespace FSHelper.Nagios.Model
{
    #region

    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    #endregion

    [Table("nagios_services")]
    public class NagiosServices
    {
        [Key]
        [Column("service_id")]
        public int ServiceId { get; set; }

        [Column("host_object_id")]
        public int HostObjectId { get; set; }

        [Column("service_object_id")]
        public int ServiceObjectId { get; set; }

        [Column("display_name")]
        public string ServiceDisplayName { get; set; }
    }
}