namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DiscoveryChecksum")]
    public partial class DiscoveryChecksum
    {
        [Key]
        [Column(Order = 0)]
        public int DiscoveryCheckID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(20)]
        public string ViewName { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(255)]
        public string Version { get; set; }

        [Key]
        [Column("DiscoveryChecksum", Order = 3)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int DiscoveryChecksum1 { get; set; }

        [Key]
        [Column(Order = 4)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int RootMachineObjID { get; set; }

        [Key]
        [Column(Order = 5)]
        [StringLength(255)]
        public string ServerName { get; set; }

        [Key]
        [Column(Order = 6)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int TotalCount { get; set; }
    }
}
