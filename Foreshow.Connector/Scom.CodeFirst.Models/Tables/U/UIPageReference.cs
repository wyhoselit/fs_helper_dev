namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("UIPageReference")]
    public partial class UIPageReference
    {
        public Guid UIPageReferenceId { get; set; }

        [Required]
        [StringLength(256)]
        public string UIPageReferenceName { get; set; }

        public Guid UIPageSetId { get; set; }

        public Guid UIPageId { get; set; }

        public int UIPageOrder { get; set; }

        public Guid? TitleId { get; set; }

        [StringLength(256)]
        public string TitleName { get; set; }

        public Guid? SubTitleId { get; set; }

        [StringLength(256)]
        public string SubTitleName { get; set; }

        public Guid? TabId { get; set; }

        [StringLength(256)]
        public string TabName { get; set; }

        public string InputParameters { get; set; }

        public string InputTransform { get; set; }

        public Guid ManagementPackId { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public byte Usage { get; set; }

        public virtual UIPageSet UIPageSet { get; set; }
    }
}
