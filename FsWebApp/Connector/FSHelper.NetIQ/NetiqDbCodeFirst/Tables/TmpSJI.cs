namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TmpSJI")]
    public partial class TmpSJI
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int spid { get; set; }

        [Column(TypeName = "text")]
        public string kpp { get; set; }
    }
}
