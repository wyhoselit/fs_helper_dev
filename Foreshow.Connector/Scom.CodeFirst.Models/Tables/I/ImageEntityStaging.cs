namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ImageEntityStaging")]
    public partial class ImageEntityStaging
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(256)]
        public string ImageName { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid ImageId { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid ManagementPackId { get; set; }

        public byte[] Imagedata { get; set; }

        [Key]
        [Column(Order = 3)]
        public byte ImageAccessibility { get; set; }

        public string Metadata { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(100)]
        public string ImageCategory { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }
    }
}
