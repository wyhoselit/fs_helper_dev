namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class AemCrashCounter
    {
        [Key]
        [Column(Order = 0)]
        public Guid SourceEntityId { get; set; }

        [Key]
        [Column(Order = 1)]
        public DateTime TimeAdded { get; set; }

        public byte EntityTypeId { get; set; }

        public int HitCount { get; set; }

        public DateTime LastModified { get; set; }
    }
}
