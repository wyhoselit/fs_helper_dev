using System;
using System.ComponentModel;
using FSPSHelper.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;

namespace FSPSHelper.Helper
{
    public static class JsonExtensions
    {
        public static JToken GetJToken(this JToken thisToken, string key)
        {
            if (thisToken.IsNull()) return null;

            if (thisToken.Type == JTokenType.Object)
            {
                return ((JObject) thisToken).GetValue(key, StringComparison.OrdinalIgnoreCase);
            }

            if (thisToken.Type == JTokenType.Array)
            {
                foreach (var c in thisToken)
                {
                    //20 09 26
                    if (c.Type == JTokenType.Object)
                    {
                        var current = ((JObject)c).GetValue(key, StringComparison.OrdinalIgnoreCase);
                        if (current.IsNotNull()) return current;
                    }
                    else
                    {
                        var current =  thisToken.Root.SelectToken($"$..{key}");
                        if (current.IsNotNull()) return current;
                    }
                }
            }

            return thisToken.Root.SelectToken($"$..{key}");
        }

        public static JObject GetJObject(this JObject thisObj, string key)
        {
            //https://stackoverflow.com/questions/35704390/possible-to-search-case-insensitive-with-jsonpath
            //https://stackoverflow.com/questions/49886411/json-net-jtoken-keys-are-case-sensitive
            if (thisObj.Type == JTokenType.Object)
            {
                return (JObject) thisObj.GetValue(key, StringComparison.OrdinalIgnoreCase);
            }
            
            return (JObject) thisObj.SelectToken($"$..{key}");

            //JToken value;

            //jtoken.TryGetValue(key, StringComparison.OrdinalIgnoreCase, out value);
            //return value;
        }

        public static JObject ToJObject(this object obj)
        {
            //https://stackoverflow.com/questions/21991223/convert-object-of-any-type-to-jobject-with-json-net
            if (obj.IsNull()) return null;

            return JObject.FromObject(obj);
        }

        public static string ToJson(this object obj, JsonFormatting format = JsonFormatting.None)
        {
            if (!Enum.IsDefined(typeof(JsonFormatting), format))
                throw new InvalidEnumArgumentException(nameof(format), (int) format, typeof(JsonFormatting));
            try
            {
                var settings = new JsonSerializerSettings
                {
                    ContractResolver =
                        new CamelCasePropertyNamesContractResolver
                            ()
                };

                return obj.IsNull() ? string.Empty : JsonConvert.SerializeObject(obj, format.ToFormatting(), settings);
            }
            catch (Exception)
            {
                return null;
            }
        }

        public static string ToJsonNullIgnore(this object obj, JsonFormatting format = JsonFormatting.None)
        {
            try
            {
                //http://stackoverflow.com/questions/6507889/how-to-ignore-a-property-in-class-if-null-using-json-net
                var settings = new JsonSerializerSettings();
                settings.NullValueHandling = NullValueHandling.Ignore;
                settings.Formatting = format.ToFormatting();
                settings.ContractResolver = new CamelCasePropertyNamesContractResolver();

                return obj.IsNull() ? string.Empty : JsonConvert.SerializeObject(obj, settings);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public static OperationStatus ToObject(this string jsonString)
        {
            try
            {
                var opStatus = new OperationStatus();
                if (string.IsNullOrEmpty(jsonString))
                {
                    opStatus.Status = false;
                    opStatus.Message = $"[{jsonString}] is empty";
                    return opStatus;
                }

                if (jsonString.Trim().StartsWith("["))
                {
                    opStatus.Message = "JArray";
                    opStatus.Data = JsonConvert.DeserializeObject<JArray>(jsonString);
                    return opStatus;
                }

                //https://github.com/json-path/JsonPath
                //https://goessner.net/articles/JsonPath/
                opStatus.Message = "JObject";
                opStatus.Data = JsonConvert.DeserializeObject<JObject>(jsonString);
                return opStatus;
            }
            catch (Exception e)
            {
                var opStatus = OperationStatus.CreateFromException("ToObject Error", e);
                opStatus.Data = jsonString;
                return opStatus;
            }
        }

        public static Formatting ToFormatting(this JsonFormatting value)
        {
            switch (value)
            {
                case JsonFormatting.Indented:
                    return Formatting.Indented;

                case JsonFormatting.None:
                default:
                    return Formatting.None;
            }
        }
    }
}