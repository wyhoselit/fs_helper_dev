#region

using System;
using Foreshow.Helper.Model;

#endregion

namespace Foreshow.Helper.FET.Model
{
    [Serializable]
    public class FetSocketCount
    {
        public DateTime TimeStamp { get; set; }
        public string Initial { get; set; }
        public string Col1 { get; set; }
        public double Col2 { get; set; }
        public double Col3 { get; set; }
        public double Col4 { get; set; }
        public override string ToString()
        {
            return this.ToJson(JsonFormatting.Indented);
        }
    }

    

}