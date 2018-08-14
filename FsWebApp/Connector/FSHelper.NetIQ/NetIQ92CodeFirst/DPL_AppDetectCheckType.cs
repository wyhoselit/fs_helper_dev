namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class DPL_AppDetectCheckType
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IDCheckType { get; set; }

        public int? IDAppDetect { get; set; }

        public int? TypeID { get; set; }

        [StringLength(400)]
        public string CheckTypeName { get; set; }

        [MaxLength(8)]
        public byte[] tStamp { get; set; }
    }
}
