namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class MySubscription
    {
        [Key]
        public Guid RuleEntityId { get; set; }

        [Required]
        [StringLength(100)]
        public string UserSID { get; set; }

        public DateTime LastModified { get; set; }

        public virtual Rule Rule { get; set; }
    }
}
