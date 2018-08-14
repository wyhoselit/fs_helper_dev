namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class CC_MPropertyValue_temp
    {
        public Guid? SessionGuid { get; set; }

        [Key]
        [Column(Order = 0)]
        public Guid PropID { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int PropEntityID { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int PropStatus { get; set; }

        [Column(TypeName = "ntext")]
        public string PropValueText { get; set; }

        [Column(TypeName = "image")]
        public byte[] PropValueBinary { get; set; }

        [Key]
        [Column(Order = 3)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Status { get; set; }

        [Key]
        [Column(Order = 4)]
        [MaxLength(8)]
        public byte[] RowStamp { get; set; }
    }
}
