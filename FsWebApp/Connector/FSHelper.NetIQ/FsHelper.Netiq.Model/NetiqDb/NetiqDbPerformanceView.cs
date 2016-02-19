using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsHelper.Netiq.Model.NetiqDb
{
    public class NetiqDbPerformanceView
    {
        public NetiqDbPerformanceView()
        {
            DataHeader = new NetiqDbDataHeader();
            VDataHeader = new NetiqDbvDataHeader();
            Object = new NetiqDbObject();
            Job = new NetiqDbJob();
            VTimezone = new NetiqVTimezone();;
        }
        public NetiqDbDataHeader DataHeader { get; set; }
        public NetiqDbvDataHeader VDataHeader { get; set; }
        public NetiqDbObject Object { get; set; }
        public NetiqDbJob Job { get; set; }
        public NetiqVTimezone VTimezone { get; set; }
    }
}
