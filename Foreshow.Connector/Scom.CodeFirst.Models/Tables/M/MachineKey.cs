namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MachineKey")]
    public partial class MachineKey
    {
        [Key]
        public int InternalId { get; set; }

        [Required]
        [StringLength(500)]
        public string ServerName { get; set; }

        [Required]
        public byte[] PublicKey { get; set; }

        [Required]
        public byte[] MasterKey { get; set; }

        [Required]
        public byte[] MasterIV { get; set; }

        public bool ActiveInd { get; set; }

        public DateTime LastModified { get; set; }
    }
}
