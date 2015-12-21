namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ImplicitUserRoleAdministratorState")]
    public partial class ImplicitUserRoleAdministratorState
    {
        [Key]
        [Column(Order = 0)]
        public Guid RuleId { get; set; }

        public long? EntityTransactionLogId { get; set; }

        public long? EntityChangeLogId { get; set; }

        public long? EventCount { get; set; }

        public string ErrorMessage { get; set; }

        [Key]
        [Column(Order = 1)]
        public DateTime LastModified { get; set; }

        public long? LastNonZeroEventCount { get; set; }

        public DateTime? LastNonZeroEventCountLastModified { get; set; }

        public string LastErrorMessage { get; set; }

        public DateTime? LastErrorMessageLastModified { get; set; }

        public virtual Rule Rule { get; set; }
    }
}
