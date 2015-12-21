namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DeploymentSelectorOutput")]
    public partial class DeploymentSelectorOutput
    {
        public int DeploymentSelectorOutputId { get; set; }

        [Column(TypeName = "xml")]
        [Required]
        public string OutputDocument { get; set; }

        public Guid PackTransactionId { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }
    }
}
