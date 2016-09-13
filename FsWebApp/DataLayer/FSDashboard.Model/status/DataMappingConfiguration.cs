using System.Xml.Serialization;

namespace FsDashboard.Model.status
{
    /// <remarks />
    [XmlType(AnonymousType = true,
        Namespace = "clr-namespace:Status.DataConnector.Common.Structures;assembly=Status.DataConnecto" +
                    "r.Common")]
    [XmlRoot(Namespace = "clr-namespace:Status.DataConnector.Common.Structures;assembly=Status.DataConnecto" +
                         "r.Common", IsNullable = false)]
    public class DataMappingConfiguration
    {
        /// <remarks />
        [XmlElement("DataMappingConfiguration.DataMappings")]
        public DataMappingConfigurationDataMappingConfigurationDataMappings DataMappingConfigurationDataMappings { get;
            set; }

        /// <remarks />
        [XmlElement("DataMappingConfiguration.StatusServer")]
        public DataMappingConfigurationDataMappingConfigurationStatusServer DataMappingConfigurationStatusServer { get;
            set; }

        /// <remarks />
        [XmlElement("DataMappingConfiguration.DataProvider")]
        public DataMappingConfigurationDataMappingConfigurationDataProvider DataMappingConfigurationDataProvider { get;
            set; }

        /// <remarks />
        [XmlElement("DataMappingConfiguration.HeartbeatProperties")]
        public DataMappingConfigurationDataMappingConfigurationHeartbeatProperties
            DataMappingConfigurationHeartbeatProperties { get; set; }

        /// <remarks />
        [XmlAttribute]
        public string DisplayName { get; set; }

        /// <remarks />
        [XmlAttribute]
        public string Id { get; set; }

        /// <remarks />
        [XmlAttribute]
        public string IsEnabled { get; set; }

        /// <remarks />
        [XmlAttribute]
        public string UseLocalTime { get; set; }
    }

    /// <remarks />
    [XmlType(AnonymousType = true,
        Namespace = "clr-namespace:Status.DataConnector.Common.Structures;assembly=Status.DataConnecto" +
                    "r.Common")]
    public class DataMappingConfigurationDataMappingConfigurationDataMappings
    {
        /// <remarks />
        [XmlElement(Namespace = "http://schemas.microsoft.com/winfx/2006/xaml")]
        public Array Array { get; set; }
    }

    /// <remarks />
    [XmlType(AnonymousType = true, Namespace = "http://schemas.microsoft.com/winfx/2006/xaml")]
    [XmlRoot(Namespace = "http://schemas.microsoft.com/winfx/2006/xaml", IsNullable = false)]
    public class Array
    {
        /// <remarks />
        public object Null { get; set; }

        /// <remarks />
        [XmlElement("DataMappingItem",
            Namespace = "clr-namespace:Status.DataConnector.Common.Structures;assembly=Status.DataConnecto" +
                        "r.Common")]
        public DataMappingItem[] DataMappingItem { get; set; }

        /// <remarks />
        [XmlAttribute]
        public string Type { get; set; }
    }

    /// <remarks />
    [XmlType(AnonymousType = true,
        Namespace = "clr-namespace:Status.DataConnector.Common.Structures;assembly=Status.DataConnecto" +
                    "r.Common")]
    [XmlRoot(Namespace = "clr-namespace:Status.DataConnector.Common.Structures;assembly=Status.DataConnecto" +
                         "r.Common", IsNullable = false)]
    public class DataMappingItem
    {
        /// <remarks />
        [XmlAttribute]
        public string ServerItemBrowsePath { get; set; }

        /// <remarks />
        [XmlAttribute]
        public string DataItemBrowsePath { get; set; }

        /// <remarks />
        [XmlAttribute]
        public string MappingMode { get; set; }

        /// <remarks />
        [XmlAttribute]
        public string ServerMonitoringMode { get; set; }

        /// <remarks />
        [XmlAttribute]
        public ushort ServerUpdateRate { get; set; }

        /// <remarks />
        [XmlAttribute]
        public string ProviderMonitoringMode { get; set; }

        /// <remarks />
        [XmlAttribute]
        public ushort ProviderUpdateRate { get; set; }

        /// <remarks />
        [XmlAttribute]
        public string InitialValue { get; set; }
    }

    /// <remarks />
    [XmlType(AnonymousType = true,
        Namespace = "clr-namespace:Status.DataConnector.Common.Structures;assembly=Status.DataConnecto" +
                    "r.Common")]
    public class DataMappingConfigurationDataMappingConfigurationStatusServer
    {
        /// <remarks />
        public DataMappingConfigurationDataMappingConfigurationStatusServerStatusServerConnection StatusServerConnection
        { get; set; }
    }

    /// <remarks />
    [XmlType(AnonymousType = true,
        Namespace = "clr-namespace:Status.DataConnector.Common.Structures;assembly=Status.DataConnecto" +
                    "r.Common")]
    public class DataMappingConfigurationDataMappingConfigurationStatusServerStatusServerConnection
    {
        /// <remarks />
        [XmlElement("StatusServerConnection.AlternateEndpointUris")]
        public
            DataMappingConfigurationDataMappingConfigurationStatusServerStatusServerConnectionStatusServerConnectionAlternateEndpointUris
            StatusServerConnectionAlternateEndpointUris { get; set; }

        /// <remarks />
        [XmlAttribute]
        public string EndpointURI { get; set; }

        /// <remarks />
        [XmlAttribute]
        public string SecurityPolicy { get; set; }

        /// <remarks />
        [XmlAttribute]
        public string MessageSecurityMode { get; set; }

        /// <remarks />
        [XmlAttribute]
        public string DisplayName { get; set; }

        /// <remarks />
        [XmlAttribute]
        public string Id { get; set; }

        /// <remarks />
        [XmlAttribute]
        public string UseCurrentUser { get; set; }

        /// <remarks />
        [XmlAttribute]
        public string Username { get; set; }

        /// <remarks />
        [XmlAttribute]
        public string Password { get; set; }

        /// <remarks />
        [XmlAttribute]
        public string Certificate { get; set; }

        /// <remarks />
        [XmlAttribute]
        public ushort SessionTimeout { get; set; }

        /// <remarks />
        [XmlAttribute]
        public ushort OperationTimeout { get; set; }

        /// <remarks />
        [XmlAttribute]
        public ushort SubscriptionLifeTime { get; set; }

        /// <remarks />
        [XmlAttribute]
        public ushort KeepAlive { get; set; }

        /// <remarks />
        [XmlAttribute]
        public string EnableUserLogin { get; set; }

        /// <remarks />
        [XmlAttribute]
        public string AlwaysUseMainEndpoint { get; set; }
    }

    /// <remarks />
    [XmlType(AnonymousType = true,
        Namespace = "clr-namespace:Status.DataConnector.Common.Structures;assembly=Status.DataConnecto" +
                    "r.Common")]
    public class
        DataMappingConfigurationDataMappingConfigurationStatusServerStatusServerConnectionStatusServerConnectionAlternateEndpointUris
    {
        /// <remarks />
        [XmlElement(Namespace = "http://schemas.microsoft.com/winfx/2006/xaml")]
        public Array Array { get; set; }
    }

    /// <remarks />
    [XmlType(AnonymousType = true,
        Namespace = "clr-namespace:Status.DataConnector.Common.Structures;assembly=Status.DataConnecto" +
                    "r.Common")]
    public class DataMappingConfigurationDataMappingConfigurationDataProvider
    {
        /// <remarks />
        [XmlElement(Namespace = "clr-namespace:FsWeb.Status.Provider;assembly=FsWeb.Status.Provider")]
        public FsWebProvider FsWebProvider { get; set; }
    }

    /// <remarks />
    [XmlType(AnonymousType = true, Namespace = "clr-namespace:FsWeb.Status.Provider;assembly=FsWeb.Status.Provider")]
    [XmlRoot(Namespace = "clr-namespace:FsWeb.Status.Provider;assembly=FsWeb.Status.Provider", IsNullable = false)]
    public class FsWebProvider
    {
        /// <remarks />
        [XmlAttribute]
        public byte WebApiCacheSec { get; set; }

        /// <remarks />
        [XmlAttribute]
        public byte UpdateRate { get; set; }

        /// <remarks />
        [XmlAttribute]
        public string WebApiUrl { get; set; }

        /// <remarks />
        [XmlAttribute]
        public string ForceUpdate { get; set; }

        /// <remarks />
        [XmlAttribute]
        public string DisplayName { get; set; }

        /// <remarks />
        [XmlAttribute]
        public string Id { get; set; }

        /// <remarks />
        [XmlAttribute]
        public string ProviderTypeId { get; set; }

        /// <remarks />
        [XmlAttribute]
        public string Description { get; set; }

        /// <remarks />
        [XmlAttribute]
        public string Verbose { get; set; }

        /// <remarks />
        [XmlAttribute]
        public byte ReconnectDelay { get; set; }
    }

    /// <remarks />
    [XmlType(AnonymousType = true,
        Namespace = "clr-namespace:Status.DataConnector.Common.Structures;assembly=Status.DataConnecto" +
                    "r.Common")]
    public class DataMappingConfigurationDataMappingConfigurationHeartbeatProperties
    {
        /// <remarks />
        [XmlElement(Namespace = "http://schemas.microsoft.com/winfx/2006/xaml")]
        public Array Array { get; set; }
    }
}