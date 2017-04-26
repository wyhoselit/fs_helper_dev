using System;
using System.Xml.Serialization;

namespace FsDashboard.Model.Widget
{

    [Serializable]
    public enum FilterExpression
    {
        [XmlEnum(Name = "And")] And,
        [XmlEnum(Name = "Or")] Or,
        [XmlEnum(Name = "Not")] Not
    }
}