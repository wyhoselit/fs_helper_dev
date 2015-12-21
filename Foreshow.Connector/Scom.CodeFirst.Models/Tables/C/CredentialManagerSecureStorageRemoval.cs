namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CredentialManagerSecureStorageRemoval")]
    public partial class CredentialManagerSecureStorageRemoval
    {
        [Key]
        public Guid SecureStorageElementId { get; set; }

        public DateTime LastModified { get; set; }
    }
}
