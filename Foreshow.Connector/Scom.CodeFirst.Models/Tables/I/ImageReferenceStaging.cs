namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ImageReferenceStaging")]
    public partial class ImageReferenceStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid ImageId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid ReferenceId { get; set; }

        public Guid? ManagementPackId { get; set; }
    }
}
