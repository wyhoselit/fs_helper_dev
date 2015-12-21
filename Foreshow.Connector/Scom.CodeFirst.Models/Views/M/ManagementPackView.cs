namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ManagementPackView")]
    public partial class ManagementPackView
    {
        [Key]
        [Column(Order = 0)]
        public Guid Id { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid VersionId { get; set; }

        [Key]
        [Column(Order = 2)]
        public bool Sealed { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(256)]
        public string Name { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(256)]
        public string FriendlyName { get; set; }

        [StringLength(20)]
        public string Version { get; set; }

        [StringLength(32)]
        public string KeyToken { get; set; }

        [Key]
        [Column(Order = 5)]
        public DateTime LastModified { get; set; }

        [Key]
        [Column(Order = 6)]
        public DateTime TimeCreated { get; set; }

        [Key]
        [Column(Order = 7)]
        public bool ContentReadable { get; set; }

        public string DisplayName { get; set; }

        [StringLength(3)]
        public string LanguageCode { get; set; }

        public string Description { get; set; }
    }
}
