namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ComponentOverridesStaging")]
    public partial class ComponentOverridesStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid ComponentOverrideId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(256)]
        public string ComponentOverrideName { get; set; }

        [Key]
        [Column(Order = 3)]
        public Guid ComponentOverrideTypeId { get; set; }

        public string ComponentOverrideContext { get; set; }

        [Key]
        [Column(Order = 4)]
        public string ComponentOverrideXml { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }
    }
}
