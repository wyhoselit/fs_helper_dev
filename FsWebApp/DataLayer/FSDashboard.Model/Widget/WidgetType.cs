using System.Xml.Serialization;

namespace FsDashboard.Model.Widget
{
    public enum WidgetType
    {
        [XmlEnum(Name = "HealthState")] HealthState,
        [XmlEnum(Name = "Performance")] Performance,
        [XmlEnum(Name = "Alert")] Alert
    }
}