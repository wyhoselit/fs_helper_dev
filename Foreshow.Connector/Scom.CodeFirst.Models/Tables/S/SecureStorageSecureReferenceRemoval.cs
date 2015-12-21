namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("SecureStorageSecureReferenceRemoval")]
    public partial class SecureStorageSecureReferenceRemoval
    {
        [Key]
        public Guid SecureStorageReferenceId { get; set; }

        public Guid? SecureStorageElementId { get; set; }

        public Guid SecureReferenceId { get; set; }

        public Guid? HealthServiceId { get; set; }

        public DateTime? LastModified { get; set; }
    }
}
