namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ImageReference")]
    public partial class ImageReference
    {
        [Key]
        [Column(Order = 0)]
        public Guid ImageId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid ReferenceId { get; set; }

        public Guid ManagementPackId { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public Guid? ImageReferenceId { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }
    }
}
