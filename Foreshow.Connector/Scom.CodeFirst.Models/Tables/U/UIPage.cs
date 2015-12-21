namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("UIPage")]
    public partial class UIPage
    {
        public Guid UIPageId { get; set; }

        [Required]
        [StringLength(256)]
        public string UIPageName { get; set; }

        public Guid ManagementPackId { get; set; }

        public byte UIPageAccessibility { get; set; }

        public Guid? UIPageAssembly { get; set; }

        [StringLength(256)]
        public string UIPageType { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }
    }
}
