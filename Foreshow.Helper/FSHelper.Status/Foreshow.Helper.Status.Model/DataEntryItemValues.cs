using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Foreshow.Helper.Status.Model
{
    public class DataEntryItemValues : List<DataEntryItemValue>
    {
        public DataEntryItemValues()
        {
            
        }

        public DataEntryItemValues(params DataEntryItemValue[] itemValues)
        {
            AddRange(itemValues);
        }


    }
}
