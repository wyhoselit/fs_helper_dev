namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$SiteContext")]
    public partial class MT_Microsoft_SystemCenter_SiteContext
    {
        [Key]
        public Guid RelationshipId { get; set; }

        public Guid SiteContextOwnerId_2A841CAE_93E8_4BDD_5491_9E4AAF8B5C9A { get; set; }
    }
}
