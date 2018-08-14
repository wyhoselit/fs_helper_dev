namespace FsHelper.Netiq.Model.NetiqDb
{
    public class NetiqDbPerformanceView
    {
        public NetiqDbPerformanceView()
        {
        }

        public NetiqDbDataHeader DataHeader { get; set; } = new NetiqDbDataHeader();
        //public NetiqDbvDataHeader VDataHeader { get; set; }
        public NetiqDbObject MachineObject { get; set; } = new NetiqDbObject();
        public NetiqDbObject ServerObject { get; set; } = new NetiqDbObject();
        public NetiqDbObject Object { get; set; } = new NetiqDbObject();
        public NetiqDbJob Job { get; set; } = new NetiqDbJob();
        //public NetiqVTimezone VTimezone { get; set; } = new NetiqVTimezone();
        public NetiqDbTimezone Timezone { get; set; } = new NetiqDbTimezone();
    }
}