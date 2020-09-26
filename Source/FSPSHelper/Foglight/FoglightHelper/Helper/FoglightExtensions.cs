using System;
using System.Collections.Generic;
using System.Text;
using FSPSHelper.Helper;
using Newtonsoft.Json.Linq;

namespace FoglightHelper
{
    public static  partial class FoglightExtensions
    {
        public static JToken GetValueByUniqueId(this JToken thisToken, object uniqueId)
        {

            //https://www.newtonsoft.com/json/help/html/SelectToken.htm
            //https://goessner.net/articles/JsonPath/
            if (thisToken.IsNull()) return null;
            var query = $"$..*[?(@.uniqueId == '{uniqueId}')]";

            var thisV = thisToken.Root.SelectToken(query);
            //20 09 26
            if (thisV.IsNull())
            {
                var isnull = "test";
            }
            return thisV;
        }
    }
    
}
