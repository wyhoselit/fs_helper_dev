namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class DPL_CheckSum
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ID { get; set; }

        [StringLength(400)]
        public string Name { get; set; }

        [StringLength(1024)]
        public string CheckSum { get; set; }

        [MaxLength(8)]
        public byte[] tStamp { get; set; }
    }
}
