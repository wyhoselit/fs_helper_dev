using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;

namespace fsWeb.WebApp.Core
{
    public class CustomJsonSerializer : JsonSerializer
    {
        public CustomJsonSerializer()
        {
            ContractResolver = new CamelCasePropertyNamesContractResolver();
            Converters.Add(new StringEnumConverter
            {
                AllowIntegerValues = false,
                CamelCaseText = false
            });
            //http://beletsky.net/2012/08/camelcase-json-formatting-for-nancyfx.html
            Formatting = Formatting.Indented;
            ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
        }
    }
}