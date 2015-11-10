using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;
using Foreshow.Helper.Model;

namespace FSHelper.Nagios.Model
{
    public class NagiosServiceStateFilter: NagiosServiceStateView
    {
        private List<string> _hostGroups = new List<string>();
        private List<string> _hostAliases = new List<string>();
        private List<string> _hostAddress = new List<string>(); 
        private List<string> _serviceDisplayNames = new List<string>();
        private string _splitBy = " ";
        public List<string> HostGroups
        {
            get { return _hostGroups; }
            set { _hostGroups = value; }
        }

        public List<string> HostAliases {
            get { return _hostAliases; }
            set { _hostAliases = value; } 
        }

        public List<string> HostAddresses
        {
            get { return _hostAddress; }
            set { _hostAddress = value; } 
        } 
        public List<string> ServiceDisplayNames
        {
            get { return _serviceDisplayNames; }
            set { _serviceDisplayNames = value; } 
        } 
        public DoubleRange ServiceCurrentStateRange { get; set; }

        public DateRange ServiceUpdateRange { get; set; }
        public string SplitBy
        {
            get{ return _splitBy; }
            set{ _splitBy = value;}
        }

        public override string ToString()
        {
            return this.ToJson();
        }
        public  bool IsEmpty
        {
            get
            {
                return Equals(new NagiosServiceStateFilter())
                    || this.GetType().GetProperties().All(prop => !prop.GetValue(this, null).IsNotNull());
            }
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

            return Equals((NagiosServiceStateFilter) obj);
            
        }

        protected bool Equals(NagiosServiceStateFilter other)
        {
            return string.Equals(HostGroup, other.HostGroup, StringComparison.OrdinalIgnoreCase)
                   && string.Equals(HostAlias, other.HostAlias, StringComparison.OrdinalIgnoreCase)
                   && string.Equals(_splitBy, other._splitBy, StringComparison.OrdinalIgnoreCase)
                   && string.Equals(HostDisplayName, other.HostDisplayName, StringComparison.OrdinalIgnoreCase)
                   && string.Equals(HostAddress, other.HostAddress, StringComparison.OrdinalIgnoreCase)
                   && string.Equals(ServiceDisplayName, other.ServiceDisplayName, StringComparison.OrdinalIgnoreCase)
                   && Equals(ServiceCurrentState, other.ServiceCurrentState)
                   && string.Equals(ServicePerfData, other.ServicePerfData, StringComparison.OrdinalIgnoreCase)
                   && string.Equals(ServiceOutput, other.ServiceOutput, StringComparison.OrdinalIgnoreCase)
                   && Equals(StatusUpdateTime , other.StatusUpdateTime)
                   && Equals(ServiceUpdateRange, other.ServiceUpdateRange)
                   && Equals(ServiceUpdateRange, other.ServiceUpdateRange)
                   && HostGroups.IsEqual(other.HostGroups, StringComparer.OrdinalIgnoreCase)
                   && HostAddresses.IsEqual(other.HostAddresses, StringComparer.OrdinalIgnoreCase)
                   && HostAliases.IsEqual(other.HostAliases, StringComparer.OrdinalIgnoreCase)
                   && ServiceDisplayNames.IsEqual(other.ServiceDisplayNames, StringComparer.OrdinalIgnoreCase);
        }


// override object.GetHashCode
        public override int GetHashCode()
        {
            unchecked
            {
                var hashCode = HostAlias.IsNull() ? HostAlias.GetHashCode() : 0;
                hashCode = (hashCode*397)
                           ^ (HostAddress.IsNull() ? HostAddress.GetHashCode() : 0);

                return hashCode;
            }
        }
    }
}
