using System.Collections.Generic;

namespace FSHelper.Icinga.Model
{
    public class IcingaDbHostGroups
    {
        public int HostObjectId { get; set; }
        public int InstanceId { get; set; }
        public List<string> Group { get; set; } = new List<string>();
        public string Groups { get; set; }
    }
}