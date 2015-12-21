namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("UIPageReferenceStaging")]
    public partial class UIPageReferenceStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid UIPageReferenceId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string UIPageReferenceName { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid UIPageSetId { get; set; }

        [Key]
        [Column(Order = 3)]
        public Guid UIPageId { get; set; }

        [Key]
        [Column(Order = 4)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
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

        [Key]
        [Column(Order = 5)]
        public Guid ManagementPackId { get; set; }

        public int? InternalOrder { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        [Key]
        [Column(Order = 6)]
        public byte Usage { get; set; }
    }
}
