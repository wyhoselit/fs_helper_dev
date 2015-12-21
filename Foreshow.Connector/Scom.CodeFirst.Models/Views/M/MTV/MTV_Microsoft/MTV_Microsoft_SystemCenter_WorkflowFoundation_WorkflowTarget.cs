namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Microsoft$SystemCenter$WorkflowFoundation$WorkflowTarget")]
    public partial class MTV_Microsoft_SystemCenter_WorkflowFoundation_WorkflowTarget
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [Key]
        [Column(Order = 1)]
        public string DisplayName { get; set; }
    }
}
