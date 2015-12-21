namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("UserRoleTemplateView")]
    public partial class UserRoleTemplateView
    {
        [Key]
        [Column(Order = 0)]
        public Guid UserRoleId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid TemplateId { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long ScopeId { get; set; }
    }
}
