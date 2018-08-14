namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Preference")]
    public partial class Preference
    {
        [Key]
        [Column(Order = 0)]
        public string MachineName { get; set; }

        [Key]
        [Column(Order = 1)]
        [MaxLength(85)]
        public byte[] UserID { get; set; }

        [Key]
        [Column(Order = 2)]
        public string SectionName { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(255)]
        public string KeyName { get; set; }

        [Required]
        [StringLength(255)]
        public string Value { get; set; }
    }
}
