#region

using System.Linq;

#endregion

namespace Foreshow.Helper.FET.Model
{
    public class FetSocketCountGroupView
    {
        public string Initial { get; set; }
        public string Col1 { get; set; }

        public int Count { get; set; }
        public FetSocketCounts FetSocketCounts { get; set; }

        public virtual FetSocketCount GetLastSocketCount
        {
            get
            {
                return FetSocketCounts
                    .OrderBy(o => o.TimeStamp)
                    .Last();
            }
        }
    }
}