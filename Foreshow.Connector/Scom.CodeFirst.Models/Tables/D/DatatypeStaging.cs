namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DatatypeStaging")]
    public partial class DatatypeStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid DatatypeId { get; set; }

        public Guid? ManagementPackId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string DatatypeName { get; set; }

        [Key]
        [Column(Order = 2)]
        public byte DatatypeAccessibility { get; set; }

        public Guid? BaseDatatypeId { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public string Implementation { get; set; }

        public Guid? Assembly { get; set; }
    }
}
