namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("KPW")]
    public partial class KPW
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int KPWID { get; set; }

        public int? MachineObjID { get; set; }

        [Required]
        [MaxLength(85)]
        public byte[] CreateUserID { get; set; }

        public int CreateTime { get; set; }

        [Required]
        [StringLength(255)]
        public string Label { get; set; }

        [Required]
        [StringLength(255)]
        public string SubLabel { get; set; }

        public byte[] Val1 { get; set; }

        public byte[] Val2 { get; set; }

        public byte[] Val3 { get; set; }

        public byte[] DisplayVal1 { get; set; }

        public byte[] DisplayVal2 { get; set; }

        public byte[] DisplayVal3 { get; set; }

        public bool? IsKeyEncrypted { get; set; }

        public int? blobid { get; set; }

        public virtual Object Object { get; set; }
    }
}
