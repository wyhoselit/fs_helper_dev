#region

using System;

#endregion

namespace Foreshow.Helper.Status.Model
{
    public class DataEntryItemValue : DataEntryItemInfo
    {
        public DataEntryItemValue()
        {
        }

        public DataEntryItemValue(DataEntryItemInfo dataEntryItemInfo)
        {
            ItemName = dataEntryItemInfo.ItemName;
            MethodName = dataEntryItemInfo.MethodName;
            DataSource = dataEntryItemInfo.DataSource;
            ProfileName = dataEntryItemInfo.ProfileName;
            DataValue = dataEntryItemInfo.DataValue;
        }

        public string Value { get; set; }
        public DateTime? TimeStamp { get; set; }

        public string Area { get; set; }
    }
}