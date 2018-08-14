namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MPropertyValueText")]
    public partial class MPropertyValueText
    {
        [Key]
        [Column(Order = 0)]
        public Guid PropID { get; set; }

        public Guid? PropValueID { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int PropEntityID { get; set; }

        [Column(TypeName = "ntext")]
        [Required]
        public string PropValue { get; set; }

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
