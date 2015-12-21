namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class PartitionAndGroomingSetting
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public PartitionAndGroomingSetting()
        {
            PartitionTables = new HashSet<PartitionTable>();
        }

        [Key]
        public byte ObjectId { get; set; }

        [StringLength(255)]
        public string ObjectName { get; set; }

        public bool IsPartitioned { get; set; }

        [StringLength(255)]
        public string InsertViewName { get; set; }

        [StringLength(255)]
        public string GroomingSproc { get; set; }

        public byte? DaysToKeep { get; set; }

        public DateTime? GroomingRunTime { get; set; }

        public DateTime? DataGroomedMaxTime { get; set; }

        public bool IsInternal { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<PartitionTable> PartitionTables { get; set; }
    }
}
