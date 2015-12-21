namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CredentialManagerSecureStorage")]
    public partial class CredentialManagerSecureStorage
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public CredentialManagerSecureStorage()
        {
            CredentialHealthServices = new HashSet<CredentialHealthService>();
            SecureStorageSecureReferences = new HashSet<SecureStorageSecureReference>();
        }

        [Key]
        public Guid SecureStorageElementId { get; set; }

        [Required]
        [MaxLength(40)]
        public byte[] SecureStorageId { get; set; }

        [StringLength(255)]
        public string Name { get; set; }

        [StringLength(4000)]
        public string Description { get; set; }

        [StringLength(255)]
        public string UserName { get; set; }

        [StringLength(255)]
        public string Domain { get; set; }

        public int Type { get; set; }

        public byte[] Data { get; set; }

        [MaxLength(20)]
        public byte[] DataHash { get; set; }

        public bool IsSystem { get; set; }

        [StringLength(255)]
        public string AssemblyQualifiedName { get; set; }

        [StringLength(4000)]
        public string ConfigurationXml { get; set; }

        public byte[] ConfigExtensionData { get; set; }

        public DateTime LastModified { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CredentialHealthService> CredentialHealthServices { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<SecureStorageSecureReference> SecureStorageSecureReferences { get; set; }
    }
}
