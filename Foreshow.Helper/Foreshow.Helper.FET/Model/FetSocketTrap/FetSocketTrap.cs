#region

using System;
using System.ComponentModel.DataAnnotations;
using Foreshow.Helper.Model;

#endregion

namespace Foreshow.Helper.FET.Model
{
    [Serializable]
    public class FetSocketTrap
    {
        [Key]
        public string Node { get; set; }
        public string AlertGroup { get; set; }
        public string AlertKey { get; set; }
        public string Trapname { get; set; }
        public string Severity { get; set; }


        public DateTime TimeStamp { get; set; }
        public string Initial { get; set; }
        public string Identifier { get; set; }

        public string Summary { get; set; }
        public DateTime LastOccurrence { get; set; }

        public override string ToString()
        {
            return this.ToJson(JsonFormatting.Indented);
        }
    }
}