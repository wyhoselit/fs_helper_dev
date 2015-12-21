namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class MigrationElement
    {
        [Key]
        [Column(Order = 0)]
        public Guid OldElementId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string OldElementName { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(512)]
        public string ElementType { get; set; }

        [Key]
        [Column(Order = 3)]
        public Guid NewElementId { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(256)]
        public string NewElementName { get; set; }
    }
}
