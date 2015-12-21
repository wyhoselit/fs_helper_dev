namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("UIPageStaging")]
    public partial class UIPageStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid UIPageId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string UIPageName { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 3)]
        public byte UIPageAccessibility { get; set; }

        public Guid? UIPageAssembly { get; set; }

        [StringLength(256)]
        public string UIPageType { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }
    }
}
