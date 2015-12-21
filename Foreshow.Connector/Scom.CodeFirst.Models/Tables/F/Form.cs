namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Form")]
    public partial class Form
    {
        public Guid FormId { get; set; }

        public Guid ManagementPackId { get; set; }

        [Required]
        [StringLength(255)]
        public string FormName { get; set; }

        public byte FormAccessibility { get; set; }

        public Guid? FormTarget { get; set; }

        public string FormConfiguration { get; set; }

        public Guid? FormAssembly { get; set; }

        public Guid? BaseForm { get; set; }

        [StringLength(2000)]
        public string FormTypeName { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }
    }
}
