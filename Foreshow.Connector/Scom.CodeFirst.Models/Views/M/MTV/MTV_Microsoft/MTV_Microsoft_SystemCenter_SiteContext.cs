namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Microsoft$SystemCenter$SiteContext")]
    public partial class MTV_Microsoft_SystemCenter_SiteContext
    {
        [Key]
        [Column(Order = 0)]
        public Guid RelationshipId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid SourceTypeId { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid TargetTypeId { get; set; }

        public Guid? SiteContextOwnerId_2A841CAE_93E8_4BDD_5491_9E4AAF8B5C9A { get; set; }
    }
}
