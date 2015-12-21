namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("AgentPendingAction")]
    public partial class AgentPendingAction
    {
        public Guid AgentPendingActionId { get; set; }

        [Required]
        [StringLength(255)]
        public string AgentName { get; set; }

        [StringLength(255)]
        public string ManagementServerName { get; set; }

        public int PendingActionType { get; set; }

        [Column(TypeName = "xml")]
        public string PendingActionData { get; set; }

        public DateTime LastModified { get; set; }
    }
}
