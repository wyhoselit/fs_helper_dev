#region

using System.Collections.Generic;
using System.Linq;
using Foreshow.Helper.Model;

#endregion

namespace Foreshow.Helper.FET.Model
{
    public class FetSocketCountFilter
    {
        private string _splitBy = ";";

        public FetSocketCountFilter()
        {
            Initials = new List<string>();
        }

        public DateRange TimeStampRange { get; set; }
        public string Initial { get; set; }

        public List<string> Initials { get; set; }
        public string Col1 { get; set; }
        public DoubleRange Col2 { get; set; }
        public DoubleRange Col3 { get; set; }
        public DoubleRange Col4 { get; set; }

        public string SplitBy
        {
            get { return _splitBy; }
            set { _splitBy = value; }
        }

        public override string ToString()
        {
            return this.ToJson(JsonFormatting.Indented);
        }

        public bool IsEmpty()
        {
            return
                Equals(new FetSocketCountFilter())
                ||
                (
                    TimeStampRange.IsNull()
                    && Initial.IsEmpty()
                    && Col1.IsEmpty()
                    && Col2.IsNull()
                    && Col3.IsNull()
                    && Col4.IsNull()
                    && (Initials.IsNull()
                        || !Initials.Any())
                    )
                ;
        }
    }
}