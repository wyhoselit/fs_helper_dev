namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Selector")]
    public partial class Selector
    {
        [Key]
        [Column(Order = 0)]
        public Guid SelectorId { get; set; }

        [Required]
        [StringLength(128)]
        public string SelectorName { get; set; }

        [Required]
        [StringLength(128)]
        public string SelectorEntity { get; set; }

        [Required]
        [StringLength(128)]
        public string SelectorNamespace { get; set; }

        [StringLength(1024)]
        public string SelectorPath { get; set; }

        [Required]
        [StringLength(128)]
        public string SelectorClass { get; set; }

        [Required]
        [StringLength(128)]
        public string SelectorAssembly { get; set; }

        [Required]
        [StringLength(32)]
        public string SelectorTypeEnum { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int SelectorCondition { get; set; }

        public int SelectorPriority { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }
    }
}
