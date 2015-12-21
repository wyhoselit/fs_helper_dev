namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DeploymentSelectorOutputStaging")]
    public partial class DeploymentSelectorOutputStaging
    {
        [Key]
        [Column(Order = 0, TypeName = "xml")]
        public string OutputDocument { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid PackTransactionId { get; set; }
    }
}
