using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Foreshow.Helper.Model
{
    public class LabeledString
    {
        public string Label { get; set; }
        public int Count { get; set; }
        public List<string> Members { get; set; }
    }
}
