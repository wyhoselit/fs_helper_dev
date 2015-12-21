namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("AemAppBucketInfo")]
    public partial class AemAppBucketInfo
    {
        [Key]
        [Column(Order = 0)]
        public Guid AppId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid BucketId { get; set; }

        public DateTime TimeAdded { get; set; }
    }
}
