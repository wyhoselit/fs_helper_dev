namespace FsDashboard.Model.ViewModel
{
    #region

    using System;

    using Foreshow.Helper;

    #endregion

    [Serializable]
    public class StatusDataItem //:IEquatable<StatusDataItem>
    {
        public string DisplayName { get; set; }

        public Type ItemType { get; set; }

        public int MappingId { get; set; }

        public uint Quality { get; set; }

        public DateTime TimeStamp { get; set; }= DateTime.Now;

        public object Value { get; set; }

        //public bool Equals(StatusDataItem other)
        //{
        //    if (other == null) return false;
        //    return (object.ReferenceEquals(DisplayName, other.DisplayName)
        //            || this.DisplayName.IsNotNull() && this.DisplayName.Equals(other.DisplayName)
        //        )
        //        &&
        //        (
        //            this.MappingId.Equals(other.MappingId)
        //        )
        //        &&
        //        (
        //           object.ReferenceEquals(ItemType, other.ItemType) ||
        //           this.ItemType.IsNotNull() && this.ItemType.Equals(other.ItemType)
        //        )
        //        &&
        //        (
                    
        //        )
        //        ;

        //    throw new NotImplementedException();
        //}

        public override string ToString()
        {
            return this.ToJson();
        }

    }
}