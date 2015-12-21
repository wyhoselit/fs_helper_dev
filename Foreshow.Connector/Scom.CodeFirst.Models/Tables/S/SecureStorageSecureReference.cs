namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("SecureStorageSecureReference")]
    public partial class SecureStorageSecureReference
    {
        [Key]
        public Guid SecureStorageReferenceId { get; set; }

        public Guid SecureStorageElementId { get; set; }

        public Guid SecureReferenceId { get; set; }

        public Guid? HealthServiceId { get; set; }

        public DateTime LastModified { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }

        public virtual CredentialManagerSecureStorage CredentialManagerSecureStorage { get; set; }

        public virtual SecureReference SecureReference { get; set; }
    }
}
