namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DisplayStringView")]
    public partial class DisplayStringView
    {
        [Key]
        [Column(Order = 0)]
        public Guid LTStringId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(3)]
        public string LanguageCode { get; set; }

        public string DisplayName { get; set; }

        public string Description { get; set; }

        [StringLength(256)]
        public string ElementName { get; set; }

        [StringLength(256)]
        public string SubElementName { get; set; }

        public Guid? MPElementId { get; set; }

        [Key]
        [Column(Order = 2)]
        public DateTime TimeAdded { get; set; }

        [Key]
        [Column(Order = 3)]
        public DateTime LastModified { get; set; }

        [Key]
        [Column(Order = 4)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 5)]
        public bool ContentReadable { get; set; }
    }
}
