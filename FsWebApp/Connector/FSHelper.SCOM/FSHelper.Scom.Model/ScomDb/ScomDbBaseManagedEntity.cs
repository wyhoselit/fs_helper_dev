namespace FSHelper.Scom.Model
{
    #region

    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    #endregion

    [Table("BaseManagedEntity")]
    public class ScomDbBaseManagedEntity
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int BaseManagedEntityInternalId { get; set; }

        //public Guid BaseManagedTypeId { get; set; }

        //[Required]
        public string FullName { get; set; }

        public string Path { get; set; }

        //public string Name { get; set; }

        //[Required]
        public string DisplayName { get; set; }

        //subkey
        public Guid? TopLevelHostEntityId { get; set; }

        //need
        public bool IsDeleted { get; set; }

        //public DateTime LastModified { get; set; }

        //public DateTime OverrideTimestamp { get; set; }

        //[Column(TypeName = "datetime2")]
        //public DateTime TimeAdded { get; set; }

        //public Guid? LastModifiedBy { get; set; }
    }
}