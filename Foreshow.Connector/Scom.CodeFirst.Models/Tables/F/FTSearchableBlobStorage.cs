namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("FTSearchableBlobStorage")]
    public partial class FTSearchableBlobStorage
    {
        [Key]
        public Guid BlobId { get; set; }

        [StringLength(256)]
        public string FileName { get; set; }

        [Required]
        [StringLength(256)]
        public string Extension { get; set; }

        public Guid? ManagedTypeId { get; set; }

        public byte[] Value { get; set; }
    }
}
