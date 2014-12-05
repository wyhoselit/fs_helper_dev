using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data.Entity;

namespace Foreshow.Helper.CSVHelper.Test
{
    public class Repo
    {
    }

    public class NetworkNode
    {
        public string NetworkNodeId { get; set; }

        public string Group { get; set; }

        public string ResourceAPIfSpeed { get; set; }

        public string ResourceAPIfStatus { get; set; }

        public string ResourceAPIfType { get; set; }

        public string ResourceSysName { get; set; }

        public string ResourceAPIfName { get; set; }

        public string ResourceName { get; set; }

        public string ResourceLabel { get; set; }

        public virtual List<NetworkNodeData> NetworkNodeDatas { get; set; }
    }

    public class NetworkNodeData
    {
        [Key]
        public string NetworkNodeId { get; set; }

        public DateTime Time { get; set; }

        public string InterfaceInboundPPS { get; set; }

        public string InterfaceOutboundPPS { get; set; }

        public string UniversalInboundErrorPDU { get; set; }

        public string UniversalOutboundErrorPDU { get; set; }

        public string UniversalThroughputInboundBPS { get; set; }

        public string UniversalThroughputOutboundBPS { get; set; }
    }


    public class NetworkDataFormat
    {
        //group,id,time,
        //"raw(AP~Generic~Interface~Inbound Broadcast (pps))","raw(AP~Generic~Interface~Outbound Broadcast (pps))",
        //"raw(AP~Generic~Universal~Errors~Inbound Errors (PDUs))","raw(AP~Generic~Universal~Errors~Outbound Errors (PDUs))",
        //"raw(AP~Generic~Universal~Throughput~Inbound Throughput (bps))",
        //"raw(AP~Generic~Universal~Throughput~Outbound Throughput (bps))",
        //resource[AP_ifSpeed],resource[AP_ifStatus],resource[AP_ifType],
        //resource[sysName],resource[AP.ifName],resourceName,resourceLabel

        public string Group { get; set; }

        public string Id { get; set; }

        public DateTime Time { get; set; }

        public string InterfaceInboundPPS { get; set; }

        public string InterfaceOutboundPPS { get; set; }

        public string UniversalInboundErrorPDU { get; set; }

        public string UniversalOutboundErrorPDU { get; set; }

        public string UniversalThroughputInboundBPS { get; set; }

        public string UniversalThroughputOutboundBPS { get; set; }

        public string ResourceAPIfSpeed { get; set; }

        public string ResourceAPIfStatus { get; set; }

        public string ResourceAPIfType { get; set; }

        public string ResourceSysName { get; set; }

        public string ResourceAPIfName { get; set; }

        public string ResourceName { get; set; }

        public string ResourceLabel { get; set; }

        public override string ToString()
        {
            return this.ToJson();
        }
    }

    public class NetworkDataContext : DbContext
    {
        public NetworkDataContext()
            : base("RepoDBConnection")
        {
            Database.SetInitializer<NetworkDataContext>(new CreateDatabaseIfNotExists<NetworkDataContext>());
            Configuration.ProxyCreationEnabled = false;
        }

        public DbSet<NetworkNode> NetworkNodes { get; set; }
        public DbSet<NetworkNodeData> NetworkNodeDatas { get; set; }

    }
}