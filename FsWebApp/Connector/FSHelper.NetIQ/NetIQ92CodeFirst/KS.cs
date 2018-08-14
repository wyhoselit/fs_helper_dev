namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class KS
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int KSID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string Name { get; set; }

        [StringLength(128)]
        public string OriginKSName { get; set; }

        public int? VersID { get; set; }

        public int? LangID { get; set; }

        public int? Status { get; set; }

        public int? Platform { get; set; }

        public int? CreateTime { get; set; }

        public int? CreateUserID { get; set; }

        [StringLength(256)]
        public string Comment { get; set; }

        public int? ModificationTime { get; set; }

        public int? SourceID { get; set; }

        [StringLength(20)]
        public string BuildID { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int VirtualKSID { get; set; }

        [StringLength(256)]
        public string Description { get; set; }

        [StringLength(256)]
        public string Help { get; set; }

        [StringLength(10)]
        public string Delimiter { get; set; }

        [StringLength(10)]
        public string PathDelimiter { get; set; }

        [Key]
        [Column(Order = 3, TypeName = "timestamp")]
        [MaxLength(8)]
        [Timestamp]
        public byte[] tStamp { get; set; }

        public bool? HasSensitiveData { get; set; }
    }
}
