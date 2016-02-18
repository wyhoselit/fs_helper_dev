namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("tmpMatchingObjList")]
    public partial class tmpMatchingObjList
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int typeid { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(255)]
        public string typename { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int rowid { get; set; }

        [Key]
        [Column(Order = 3, TypeName = "text")]
        public string list { get; set; }
    }
}
