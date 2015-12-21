namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Discipline")]
    public partial class Discipline
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Discipline()
        {
            DisciplineAssignments = new HashSet<DisciplineAssignment>();
        }

        public Guid DisciplineId { get; set; }

        [Required]
        [StringLength(128)]
        public string DisciplineName { get; set; }

        [Required]
        [StringLength(128)]
        public string DisciplineDisplayName { get; set; }

        [Required]
        [StringLength(255)]
        public string Description { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<DisciplineAssignment> DisciplineAssignments { get; set; }
    }
}
