namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TypeProjectionStaging")]
    public partial class TypeProjectionStaging
    {
        [Key]
        public Guid TypeProjectionId { get; set; }

        [Required]
        [StringLength(256)]
        public string TypeProjectionName { get; set; }

        public Guid ManagementPackId { get; set; }

        public Guid TypeProjectionSeed { get; set; }

        public byte Accessibility { get; set; }

        public string ComponentXML { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }
    }
}
