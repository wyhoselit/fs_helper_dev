using System.Collections.Generic;
using Nancy.Bootstrapper;
using Newtonsoft.Json;

namespace fsWeb.WebApp.Core
{
    public class JsonRegistration : IRegistrations
    {
        public IEnumerable<TypeRegistration> TypeRegistrations
        {
            //http://beletsky.net/2012/08/camelcase-json-formatting-for-nancyfx.html
            get { yield return new TypeRegistration(typeof (JsonSerializer), typeof (CustomJsonSerializer)); }
        }

        public IEnumerable<CollectionTypeRegistration> CollectionTypeRegistrations { get; protected set; }
        public IEnumerable<InstanceRegistration> InstanceRegistrations { get; protected set; }
    }
}