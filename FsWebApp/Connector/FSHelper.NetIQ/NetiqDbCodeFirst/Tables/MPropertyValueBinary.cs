namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MPropertyValueBinary")]
    public partial class MPropertyValueBinary
    {
        [Key]
        [Column(Order = 0)]
        public Guid PropID { get; set; }

        public Guid? PropValueID { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int PropEntityID { get; set; }

        [Column(TypeName = "image")]
        [Required]
        public byte[] PropValue { get; set; }

        public int Status { get; set; }

        public bool ValueSynced { get; set; }

        public DateTime? ModTime { get; set; }

        [Column(TypeName = "timestamp")]
        [MaxLength(8)]
        [Timestamp]
        public byte[] RowStamp { get; set; }

        public int? Reserved1 { get; set; }

        [StringLength(500)]
        public string Reserved2 { get; set; }

        public virtual MProperty MProperty { get; set; }
    }
}
