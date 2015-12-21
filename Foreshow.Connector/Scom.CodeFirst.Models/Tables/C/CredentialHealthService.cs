namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CredentialHealthService")]
    public partial class CredentialHealthService
    {
        [Key]
        public int InternalId { get; set; }

        public Guid CredentialHealthServiceId { get; set; }

        public Guid SecureStorageElementId { get; set; }

        public Guid? HealthServiceId { get; set; }

        public DateTime LastModified { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }

        public virtual CredentialManagerSecureStorage CredentialManagerSecureStorage { get; set; }
    }
}
