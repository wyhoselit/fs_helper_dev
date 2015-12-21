namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class PartitionTable
    {
        [Key]
        [Column(Order = 0)]
        public byte ObjectId { get; set; }

        [Key]
        [Column(Order = 1)]
        public byte PartitionId { get; set; }

        [StringLength(255)]
        public string PartitionName { get; set; }

        [Key]
        [Column(Order = 2)]
        public DateTime PartitionStartTime { get; set; }

        [Key]
        [Column(Order = 3)]
        public DateTime PartitionEndTime { get; set; }

        [Key]
        [Column(Order = 4)]
        public bool IsCurrent { get; set; }

        public virtual PartitionAndGroomingSetting PartitionAndGroomingSetting { get; set; }
    }
}
