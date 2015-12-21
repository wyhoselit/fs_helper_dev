namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("UIPageSetStaging")]
    public partial class UIPageSetStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid UIPageSetId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string UIPageSetName { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 3)]
        public Guid UIPageSetTypeDefinitionId { get; set; }

        public string UIPageSetOutputTransform { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }
    }
}
