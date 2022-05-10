using System;
using System.Collections.Generic;
using System.Linq;
using FSPSHelper.Helper;
using Newtonsoft.Json.Linq;

namespace FoglightHelper
{
    public static partial class FoglightExtensions
    {
        public static JToken GetValueByUniqueId(this JToken thisToken, object uniqueId)
        {
            //https://jsonpath.com/
            //https://www.newtonsoft.com/json/help/html/SelectToken.htm
            //https://goessner.net/articles/JsonPath/
            if (thisToken.IsNull()) return null;
            //20.10.05
            var query = $"$..[?(@.uniqueId == '{uniqueId}')]";
            //20.10.05
            //if(uniqueId.ToString() == "ea4f4b8b-c55e-4882-b874-5682f08fb080")
            //{
            //    Console.WriteLine("Call");
            //}

            //var root = thisToken.Root.Root.ToJObject();
            //21'0118
            //Path returned multiple tokens.
            var thisV = thisToken.Root.Root.SelectTokens(query) ?? new List<JToken>();
            ;
            //20 09 26
            if (thisV.IsNull())
            {
                Console.WriteLine("GetValueByUniqueId cannot get Value");
                Console.WriteLine(thisToken);
                Console.WriteLine(uniqueId);
            }

            return thisV.First();
        }
    }
}