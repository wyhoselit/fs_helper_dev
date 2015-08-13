#region

using System;

#endregion

namespace Foreshow.Helper.Status.Model
{
    public class DataEntryItemInfo
    {

        public string ItemName { get; set; }
        public string MethodName { get; set; }
        public string DataSource { get; set; }
        public string ProfileName { get; set; }
        public string DataValue { get; set; }

        public virtual string[] DataValueArray
        {
            get { return DataValue.Split(@"\"); }
        }

        public virtual string GetDataType
        {
            get
            {
                return GetDataValue(DataValueArray.Length-1);
            }
        }

        public virtual string GetNodeId
        {
            get { return GetDataValue(DataValueArray.Length-3); }
        }

        public virtual string GetDataValue(int index)
        {
            try
            {
                index = index < 0 ? 0: index;
                return index >= DataValueArray.Length ? 
                    DataValueArray[DataValueArray.Length] 
                    : DataValueArray[index];
            }
            catch (Exception)
            {
                
                return null;
            }
        }
    }
}