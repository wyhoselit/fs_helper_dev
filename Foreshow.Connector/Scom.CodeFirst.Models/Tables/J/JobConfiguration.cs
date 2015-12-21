namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("JobConfiguration")]
    public partial class JobConfiguration
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long JobInternalId { get; set; }

        public byte[] InputConfiguration { get; set; }

        public long? TaskTimeoutTicks { get; set; }

        public bool? TaskTracingFlag { get; set; }

        public bool? CanCancel { get; set; }

        public bool? CanSuspend { get; set; }

        public virtual JobStatu JobStatu { get; set; }
    }
}
