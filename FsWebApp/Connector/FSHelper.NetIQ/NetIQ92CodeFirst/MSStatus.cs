namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class MSStatus
    {
        [Key]
        [Column(Order = 0)]
        public int MSID { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int MachineObjID { get; set; }

        [Key]
        [Column(Order = 2)]
        [MaxLength(255)]
        public byte[] UUID { get; set; }

        public int? ModificationTime { get; set; }

        [Key]
        [Column(Order = 3)]
        public bool IsDown { get; set; }
    }
}
