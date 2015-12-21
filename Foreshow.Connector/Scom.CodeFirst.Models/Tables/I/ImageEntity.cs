namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ImageEntity")]
    public partial class ImageEntity
    {
        [Required]
        [StringLength(256)]
        public string ImageName { get; set; }

        [Key]
        public Guid ImageId { get; set; }

        public Guid ManagementPackId { get; set; }

        public byte[] Imagedata { get; set; }

        public byte ImageAccessibility { get; set; }

        public string Metadata { get; set; }

        [Required]
        [StringLength(100)]
        public string ImageCategory { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }
    }
}
