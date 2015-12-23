using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FSHelper.Scom.Repository.Model
{
    public class ScomDbTopLevelHostGroupView
    {
        public Guid TopLevelHostId { get; set; }

        public string Groups { get; set; }

    }
}
