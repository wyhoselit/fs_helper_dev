namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ViewsStaging")]
    public partial class ViewsStaging
    {
        [Key]
        public Guid ViewId { get; set; }

        public Guid ViewTypeId { get; set; }

        public Guid? ManagementPackId { get; set; }

        [Required]
        [StringLength(256)]
        public string ViewName { get; set; }

        public bool ViewEnabled { get; set; }

        [Required]
        [StringLength(100)]
        public string ViewCategory { get; set; }

        public byte ViewAccessibility { get; set; }

        [StringLength(200)]
        public string ViewUserId { get; set; }

        public Guid? TargetManagedTypeId { get; set; }

        public bool ViewVisible { get; set; }

        public string ConfigurationXML { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }
    }
}
