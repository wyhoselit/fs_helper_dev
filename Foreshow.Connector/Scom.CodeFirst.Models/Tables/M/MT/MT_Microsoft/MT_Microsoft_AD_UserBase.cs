namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$AD$UserBase")]
    public partial class MT_Microsoft_AD_UserBase
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(1024)]
        public string OrganizationalUnit_13D8EA29_A659_92AE_C78F_8047469D8C96 { get; set; }

        public Guid? ObjectGuid_8F760528_A519_ED48_891C_329F5CE7C62B { get; set; }

        [StringLength(256)]
        public string UPN_7641DFF7_7A20_DC04_FC1C_B6FA8715DA02 { get; set; }

        [StringLength(256)]
        public string SID_2B788C53_3ACE_8BAE_3AFE_0941D0147BA4 { get; set; }

        [StringLength(256)]
        public string DistinguishedName_CDBAEFE6_2197_3685_EA23_CAEB31D4DDFC { get; set; }

        [StringLength(256)]
        public string FQDN_3F0E386D_5F63_F206_46AB_DA9DBE372942 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
