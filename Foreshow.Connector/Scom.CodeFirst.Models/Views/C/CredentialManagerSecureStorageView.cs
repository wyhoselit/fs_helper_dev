namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CredentialManagerSecureStorageView")]
    public partial class CredentialManagerSecureStorageView
    {
        [Key]
        [Column(Order = 0)]
        public Guid Id { get; set; }

        [Key]
        [Column(Order = 1)]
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

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Type { get; set; }

        [Key]
        [Column(Order = 3)]
        public bool IsSystem { get; set; }

        [StringLength(255)]
        public string AssemblyQualifiedName { get; set; }

        [StringLength(4000)]
        public string ConfigurationXml { get; set; }

        [Key]
        [Column(Order = 4)]
        public DateTime LastModified { get; set; }
    }
}
