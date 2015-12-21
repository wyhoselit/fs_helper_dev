namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CredentialHealthServiceRemoval")]
    public partial class CredentialHealthServiceRemoval
    {
        [Key]
        public int InternalId { get; set; }

        public Guid CredentialHealthServiceId { get; set; }

        public Guid SecureStorageElementId { get; set; }

        public Guid? HealthServiceId { get; set; }

        public DateTime LastModified { get; set; }
    }
}
