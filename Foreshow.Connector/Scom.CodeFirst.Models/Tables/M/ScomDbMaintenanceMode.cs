namespace FSHelper.Scom.Model
{
    #region

    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    #endregion

    [Table("MaintenanceMode")]
    public class ScomDbMaintenanceMode
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        public bool IsInMaintenanceMode { get; set; }

        public DateTime StartTime { get; set; }

        public DateTime ScheduledEndTime { get; set; }

        public DateTime? EndTime { get; set; }

        public byte ReasonCode { get; set; }

        [StringLength(1000)]
        public string Comments { get; set; }

        [Required]
        [StringLength(200)]
        public string User { get; set; }

        public DateTime LastModified { get; set; }

        //public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}