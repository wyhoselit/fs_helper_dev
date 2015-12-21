namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("EnterpriseManagementObjectView")]
    public partial class EnterpriseManagementObjectView
    {
        [Key]
        [Column(Order = 0)]
        public Guid Id { get; set; }

        [Key]
        [Column(Order = 1)]
        public string FullName { get; set; }

        public string Name { get; set; }

        public string Path { get; set; }

        [Key]
        [Column(Order = 2)]
        public string DisplayName { get; set; }

        [Key]
        [Column(Order = 3)]
        public DateTime LastModified { get; set; }

        [Key]
        [Column(Order = 4)]
        public Guid TypedManagedEntityId { get; set; }

        [Key]
        [Column(Order = 5)]
        public Guid MonitoringClassId { get; set; }

        [Key]
        [Column(Order = 6)]
        public Guid BaseManagedEntityId { get; set; }

        [Key]
        [Column(Order = 7, TypeName = "datetime2")]
        public DateTime TimeAdded { get; set; }

        public Guid? LastModifiedBy { get; set; }
    }
}
