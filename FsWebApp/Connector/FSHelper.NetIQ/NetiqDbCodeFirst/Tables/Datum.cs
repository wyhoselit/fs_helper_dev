namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Datum
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int DataID { get; set; }

        [Key]
        [Column(Order = 1)]
        public double Value { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Time { get; set; }

        [StringLength(255)]
        public string Detailshort { get; set; }

        [Column(TypeName = "text")]
        public string Detaillong { get; set; }

        [Key]
        [Column(Order = 3)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ModificationTime { get; set; }

        public int? BiasedTime { get; set; }

        public byte? QDW_Flag { get; set; }

        public int? ReservedInteger1 { get; set; }

        public int? ReservedInteger2 { get; set; }

        [StringLength(255)]
        public string ReservedVarchar1 { get; set; }

        public virtual DataHeader DataHeader { get; set; }
    }
}
