namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("JobObject")]
    public partial class JobObject
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int JobID { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int TargetObjID { get; set; }

        public int ModificationTime { get; set; }

        public int RootSrvObjID { get; set; }

        public int Status { get; set; }

        public byte? QDW_Flag { get; set; }

        [Column(TypeName = "timestamp")]
        [MaxLength(8)]
        [Timestamp]
        public byte[] tStamp { get; set; }

        public virtual Job Job { get; set; }

        public virtual Object Object { get; set; }

        public virtual Object Object1 { get; set; }
    }
}
