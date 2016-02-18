namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class QDW_VKSObjectApp
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(256)]
        public string KSName { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int VirtualKSID { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(255)]
        public string ApplicationLevel { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(255)]
        public string LeafLevel { get; set; }
    }
}
