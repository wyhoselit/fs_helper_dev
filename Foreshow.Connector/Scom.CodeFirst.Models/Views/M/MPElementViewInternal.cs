namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MPElementViewInternal")]
    public partial class MPElementViewInternal
    {
        [Key]
        [Column(Order = 0)]
        public Guid MPElementId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string MPElementName { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(23)]
        public string MPElementType { get; set; }

        public Guid? ManagementPackId { get; set; }
    }
}
