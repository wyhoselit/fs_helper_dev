namespace FSHelper.Scom.Model
{
    #region

    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    #endregion

    [Table("Availability")]
    public class ScomDbAvailability
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        public bool IsAvailable { get; set; }

        public byte? ReasonCode { get; set; }

        public DateTime LastModified { get; set; }

        //public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}