using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsWeb.WebApp.HostServices
{
    using Nancy.Bootstrapper;

    using Newtonsoft.Json;

    public class JsonRegistration : IRegistrations
    {
        public IEnumerable<TypeRegistration> TypeRegistrations
        {
            //http://beletsky.net/2012/08/camelcase-json-formatting-for-nancyfx.html
            get
            {
                yield return new TypeRegistration(typeof(JsonSerializer), typeof(CustomJsonSerializer));
            }
        }

        public IEnumerable<CollectionTypeRegistration> CollectionTypeRegistrations { get; protected set; }
        public IEnumerable<InstanceRegistration> InstanceRegistrations { get; protected set; }

    }
}
