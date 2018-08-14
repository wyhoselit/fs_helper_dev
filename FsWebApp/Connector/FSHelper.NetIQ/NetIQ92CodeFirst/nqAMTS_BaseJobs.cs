namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class nqAMTS_BaseJobs
    {
        public Guid? JobGUID { get; set; }

        [Key]
        [StringLength(256)]
        public string Name { get; set; }

        [StringLength(4000)]
        public string Description { get; set; }

        [Column(TypeName = "xml")]
        public string XMLDefinition { get; set; }
    }
}
