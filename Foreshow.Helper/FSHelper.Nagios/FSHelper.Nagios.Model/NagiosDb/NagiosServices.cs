using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FSHelper.Nagios.Model
{
    [Table("nagios_services")]
    public class NagiosServices
    {
        
        [Key]
        [Column("service_id")]
        public int ServiceId { get; set; }

        [Column("host_object_id")]
        public int  HostObjectId{ get; set; }
        [Column("service_object_id")]
        public int  ServiceObjectId{ get; set; }
        [Column("display_name")]
        public string  ServiceDisplayName{ get; set; }


//        public virtual NagiosServiceStatus NagiosServiceStatus { get; set; }

        public virtual NagiosHosts NagiosHosts { get; set; }
    }
}
