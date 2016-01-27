using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsWeb.Models
{
    using System.ComponentModel.DataAnnotations;

    public class NagiosFilter 
    {
        [Key]
        public int Id { get; set; }

        public int NagiosConnectorId { get; set; }

        
        public bool Active { get; set; }

        public string Filter { get; set; }

        //And ? Or ?
        public bool Include { get; set; }
        
        public int Order { get; set; }

    }
}
