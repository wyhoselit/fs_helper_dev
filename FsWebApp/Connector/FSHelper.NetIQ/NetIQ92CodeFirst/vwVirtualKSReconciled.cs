namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("vwVirtualKSReconciled")]
    public partial class vwVirtualKSReconciled
    {
        [Column("Proper KS Name")]
        [StringLength(256)]
        public string Proper_KS_Name { get; set; }

        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int VirtualKSID { get; set; }

        [StringLength(256)]
        public string Name { get; set; }

        public int? ParentVKSID { get; set; }

        public int? VersID { get; set; }

        public int? LangID { get; set; }

        public int? Status { get; set; }

        public int? CreateTime { get; set; }

        public int? CreateUserID { get; set; }

        [StringLength(256)]
        public string Comment { get; set; }

        public int? IconID { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ModificationTime { get; set; }
    }
}
