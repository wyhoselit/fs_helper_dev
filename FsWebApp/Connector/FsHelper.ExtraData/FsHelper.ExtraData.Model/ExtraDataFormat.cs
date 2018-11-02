using System;
using FsDashboard.Model;

namespace FsHelper.ExtraData.Model
{
    [Serializable]
    public class ExtraDataFormat : DashboardData
    {
        public string ObjectName { get; set; }
        public string Config { get; set; }
        public string ExternalKey { get; set; }
    }
}