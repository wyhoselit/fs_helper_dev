namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("FormStaging")]
    public partial class FormStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid FormId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(255)]
        public string FormName { get; set; }

        [Key]
        [Column(Order = 3)]
        public byte FormAccessibility { get; set; }

        public Guid? FormTarget { get; set; }

        public string FormConfiguration { get; set; }

        public Guid? FormAssembly { get; set; }

        public Guid? BaseForm { get; set; }

        [StringLength(2000)]
        public string FormTypeName { get; set; }
    }
}
