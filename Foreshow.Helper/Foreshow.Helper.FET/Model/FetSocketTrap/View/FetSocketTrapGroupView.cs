#region

using System.Linq;

#endregion

namespace Foreshow.Helper.FET.Model
{
    public class FetSocketTrapGroupView
    {
        public string Node { get; set; }
        public string AlertGroup { get; set; }
        public string AlertKey { get; set; }
        public string TrapName { get; set; }
        public int Severity { get; set; }
        public int Count { get; set; }

        public FetSocketTraps FetSocketTraps { get; set; }

        public virtual FetSocketTrap GetLastSocketTrap
        {
            get
            {
                return FetSocketTraps
                    .OrderBy(o => o.TimeStamp)
                    .Last();
            }
        }
    }
}