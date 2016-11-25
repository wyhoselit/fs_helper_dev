using System;
using System.Xml.Serialization;

namespace FsDashboard.Model
{
    [Serializable]
    public enum ResolutionState
    {
        //        ResolutionState ResolutionStateName
        //254	Resolved
        //250	Scheduled
        //249	Acknowledged
        //255	Closed
        //247	Awaiting Evidence
        //248	Assigned To Engineering
        //0	New

        [XmlEnum(Name = "Unknown")]
        Unknown = -1,

        [XmlEnum(Name = "New")] New = 0,


        [XmlEnum(Name = "Awaiting Evidence")] Awaiting = 247,

        [XmlEnum(Name = "Assigned To Engineering")] Assigned = 248,

        [XmlEnum(Name = "Acknowledged")] Acknowledged = 249,

        [XmlEnum(Name = "Scheduled")] Scheduled = 250,

        [XmlEnum(Name = "Resolved")] Resolved = 254,

        [XmlEnum(Name = "Closed")] Closed = 255
    }
}