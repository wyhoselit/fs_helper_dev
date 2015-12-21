namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("SavedSearch")]
    public partial class SavedSearch
    {
        [Required]
        [StringLength(200)]
        public string UserSid { get; set; }

        public Guid SavedSearchId { get; set; }

        public Guid ViewTypeId { get; set; }

        [Required]
        [StringLength(256)]
        public string SavedSearchName { get; set; }

        public Guid? TargetManagedTypeId { get; set; }

        public Guid? InstanceId { get; set; }

        [StringLength(4000)]
        public string Description { get; set; }

        public string ConfigurationXML { get; set; }

        public virtual ViewType ViewType { get; set; }
    }
}
