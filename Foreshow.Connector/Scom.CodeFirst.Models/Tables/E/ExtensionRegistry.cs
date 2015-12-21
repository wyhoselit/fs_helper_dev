namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ExtensionRegistry")]
    public partial class ExtensionRegistry
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(1024)]
        public string Identity { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(1024)]
        public string Selector { get; set; }

        [Key]
        [Column(Order = 2, TypeName = "ntext")]
        public string Schema { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(1024)]
        public string Type { get; set; }
    }
}
