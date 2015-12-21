namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TemplateView")]
    public partial class TemplateView
    {
        [Key]
        [Column(Order = 0)]
        public Guid Id { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(256)]
        public string Name { get; set; }

        public string ConfigurationXsd { get; set; }

        [Key]
        [Column(Order = 3)]
        public string ReferencesXml { get; set; }

        public string ImplementationXml { get; set; }

        [Key]
        [Column(Order = 4)]
        public DateTime TimeAdded { get; set; }

        [Key]
        [Column(Order = 5)]
        public DateTime LastModified { get; set; }

        public bool? HasMonitoringPageSet { get; set; }

        public string DisplayName { get; set; }

        [StringLength(3)]
        public string LanguageCode { get; set; }

        public string Description { get; set; }
    }
}
