namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Rules
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Rules()
        {
            Query = new HashSet<Query>();
        }

        [Key]
        public int RuleID { get; set; }

        public Guid? RuleGUID { get; set; }

        [Required]
        [MaxLength(85)]
        public byte[] CreateUserID { get; set; }

        public int CreateTime { get; set; }

        [Required]
        [StringLength(128)]
        public string Name { get; set; }

        [Column(TypeName = "ntext")]
        [Required]
        public string XMLRule { get; set; }

        [Column(TypeName = "ntext")]
        public string SQL { get; set; }

        public int? SQLTextPointerID { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Query> Query { get; set; }
    }
}
