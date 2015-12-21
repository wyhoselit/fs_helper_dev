namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("UIDatatypeTransform")]
    public partial class UIDatatypeTransform
    {
        public int UIDatatypeTransformID { get; set; }

        public Guid DatatypeID { get; set; }

        [Required]
        [StringLength(3)]
        public string LanguageCode { get; set; }

        public Guid? ManagementPackId { get; set; }

        public string Transform { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }
    }
}
