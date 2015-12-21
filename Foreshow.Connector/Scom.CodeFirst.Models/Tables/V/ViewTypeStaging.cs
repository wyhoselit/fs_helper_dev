namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ViewTypeStaging")]
    public partial class ViewTypeStaging
    {
        [Key]
        public Guid ViewTypeId { get; set; }

        public Guid? ManagementPackId { get; set; }

        [Required]
        [StringLength(256)]
        public string ViewTypeName { get; set; }

        public byte ViewTypeAccessibility { get; set; }

        public Guid AssemblyName { get; set; }

        [StringLength(400)]
        public string AssemblyPath { get; set; }

        public string ConfigurationXSD { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }
    }
}
