namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MPropertyLastSync")]
    public partial class MPropertyLastSync
    {
        [Key]
        [StringLength(100)]
        public string TableName { get; set; }

        [Required]
        [MaxLength(8)]
        public byte[] LastMarkQDB { get; set; }

        public DateTime ModTime { get; set; }
    }
}
