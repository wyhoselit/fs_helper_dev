using System;
using System.Linq;
using Foreshow.Helper;
using Foreshow.Helper.Model;

namespace FSHelper.Icinga.Model
{

    #region

    #endregion

    public class IcingaServiceStateFilter : IcingaServiceStateView
    {
        public DoubleRange ServiceCurrentStateRange { get; set; }
        public DateRange ServiceUpdateRange { get; set; }
        public string SplitBy { get; set; } = " ";

        public bool IsEmpty
        {
            get
            {
                return Equals(new IcingaServiceStateFilter())
                       || GetType().GetProperties().All(prop => !prop.GetValue(this, null).IsNotNull());
            }
        }

        public override string ToString()
        {
            return this.ToJson();
        }

        // override object.Equals
        public override bool Equals(object obj)
        {
            //       
            // See the full list of guidelines at
            //   http://go.microsoft.com/fwlink/?LinkID=85237  
            // and also the guidance for operator== at
            //   http://go.microsoft.com/fwlink/?LinkId=85238
            //

            if (obj == null || GetType() != obj.GetType())
            {
                return false;
            }

            return Equals((IcingaServiceStateFilter) obj);
        }

        protected bool Equals(IcingaServiceStateFilter other)
        {
            //return string.Equals(this.ToJson().HashSha1(), other.ToJson().HashSha1());

            return string.Equals(HostGroup, other.HostGroup, StringComparison.OrdinalIgnoreCase)
                   && string.Equals(HostAlias, other.HostAlias, StringComparison.OrdinalIgnoreCase)
                   && string.Equals(SplitBy, other.SplitBy, StringComparison.OrdinalIgnoreCase)
                   && string.Equals(HostDisplayName, other.HostDisplayName, StringComparison.OrdinalIgnoreCase)
                   && string.Equals(HostAddress, other.HostAddress, StringComparison.OrdinalIgnoreCase)
                   && string.Equals(ServiceDisplayName, other.ServiceDisplayName, StringComparison.OrdinalIgnoreCase)
                   && Equals(ServiceCurrentState, other.ServiceCurrentState)
                   && string.Equals(ServicePerfData, other.ServicePerfData, StringComparison.OrdinalIgnoreCase)
                   && string.Equals(ServiceOutput, other.ServiceOutput, StringComparison.OrdinalIgnoreCase)
                   && Equals(StatusUpdateTime, other.StatusUpdateTime)
                   && Equals(ServiceUpdateRange, other.ServiceUpdateRange)
                   && Equals(ServiceUpdateRange, other.ServiceUpdateRange);
        }

        // override object.GetHashCode
        public override int GetHashCode()
        {
            unchecked
            {
                var hashCode = HostAlias.IsNull() ? HostAlias.GetHashCode() : 0;
                hashCode = (hashCode*397) ^ (HostAddress.IsNull() ? HostAddress.GetHashCode() : 0);

                return hashCode;
            }
        }
    }
}