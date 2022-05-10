using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using FSPSHelper.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;

namespace FSPSHelper.Helper
{
    public static class JsonExtensions
    {
        public static Dictionary<string, string> ParseJsonKeyValue(this JProperty item, string paramName)
        {
            //200929
            var jsonKeyValues = new Dictionary<string, string>(StringComparer.InvariantCultureIgnoreCase)
            {
                {
                    paramName,
                    item.Value.ToString()
                }
            };

            return jsonKeyValues;
        }


        public static Dictionary<string, string> ParseJsonArray(
            this JProperty item,
            string paramName,
            string splitWith = ".")
        {
            var jsonKeyValues = new Dictionary<string, string>(StringComparer.InvariantCultureIgnoreCase);

            var jArray = (JArray) item.Value;

            paramName = (paramName.Any() ? paramName + splitWith : "") + item.Name;

            jsonKeyValues[paramName] = item.Value.ToString();

            var currentParamName = paramName; //Need track where we are

            try
            {
                for (var i = 0; i < jArray.Count; i++)
                {
                    paramName = currentParamName;

                    paramName = paramName + "_" + i;

                    var value = jArray[i].ToString();

                    jsonKeyValues[paramName] = value;

                    if (value.Substring(0, 1) == "[")
                    {
                        //todo: problem
                        //http://stackoverflow.com/questions/18242429/how-to-deserialize-json-data
                        //List<string[]> data = JsonConvert.DeserializeObject<List<string[]>>(jsonString);
                        continue;
                    }

                    var jo = new JObject();
                    jo = JObject.Parse(value);
                    var jArrayEnum = jo.Properties();

                    foreach (var jaItem in jArrayEnum)
                    {
                        // Prior to JSON.NET VER 5.0, there was no Path property on JTokens. So we had to track the path on our own.
                        var paramNameWithJaItem = (paramName.Any() ? paramName + splitWith : "") + jaItem.Name;

                        var itemValue = jaItem.Value.ToString(Formatting.None);
                        if (itemValue.Length > 0)
                        {
                            switch (itemValue.Substring(0, 1))
                            {
                                case "[":
                                    //Recusion call to itself
                                    jsonKeyValues.AddRange(jaItem.ParseJsonArray(paramNameWithJaItem));
                                    break;

                                case "{":
                                    //Create a new JObject and parse
                                    var joObject = new JObject();
                                    joObject = JObject.Parse(itemValue);

                                    //For this value, reparse from the top
                                    jsonKeyValues.AddRange(joObject.ParseJsonProperties(paramNameWithJaItem));
                                    break;

                                default:
                                    jsonKeyValues.AddRange(jaItem.ParseJsonKeyValue(paramNameWithJaItem));
                                    break;
                            }
                        }
                    }
                } //end for loop

                paramName = currentParamName;
            }
            //catch (JsonReaderException jex)
            //{
            //    Logger.Error($"ParseJsonArray: ({item.ToJson()}) JsonReaderException: ", jex);
            //    return null;
            //}
            //catch (Exception ex)
            //{
            //    Logger.Error($"ParseJsonArray: ({item.ToJson()}) Error", ex);
            //    return null;
            //}
            catch (Exception e)
            {
                Console.WriteLine("ParseJsonArray: Error");
                Console.WriteLine(e);
            }


            return jsonKeyValues;
        }

        public static Dictionary<string, string> ParseJsonProperties(
            this JObject jObject,
            string paramName = "",
            string splitWith = ".")
        {
            // 20 09 29
            var jsonKeyValues = new Dictionary<string, string>(StringComparer.InvariantCultureIgnoreCase);

            //https://adevelopersnotes.wordpress.com/2013/11/10/parsing-json-to-key-value-pairs-with-json-net/
            var jObject_Properties = jObject.Properties();

            // Build list of valid property and object types
            JTokenType[] validPropertyValueTypes =
            {
                JTokenType.String, JTokenType.Integer, JTokenType.Float,
                JTokenType.Boolean, JTokenType.Null, JTokenType.Date,
                JTokenType.Bytes, JTokenType.Guid, JTokenType.Uri,
                JTokenType.TimeSpan
            };
            var propertyTypes = new List<JTokenType>(validPropertyValueTypes);

            JTokenType[] validObjectTypes = {JTokenType.String, JTokenType.Array, JTokenType.Object};
            var objectTypes = new List<JTokenType>(validObjectTypes);

            var currentParamName = paramName; //Need to track where we are.

            foreach (var property in jObject_Properties)
            {
                paramName = currentParamName;

                try
                {
                    if (propertyTypes.Contains(property.Value.Type))
                    {
                        jsonKeyValues.AddRange(
                            property.ParseJsonKeyValue((paramName.Any() ? paramName + splitWith : "") + property.Name));
                    }
                    else if (objectTypes.Contains(property.Value.Type))
                    {
                        //Arrays ex. { names: ["first": "John", "last" : "doe"]}
                        if (property.Value.Type == JTokenType.Array && property.Value.HasValues)
                        {
                            jsonKeyValues.AddRange(property.ParseJsonArray(paramName));
                        }

                        //Objects ex. { name: "john"}
                        if (property.Value.Type == JTokenType.Object)
                        {
                            var jo = new JObject();
                            jo = JObject.Parse(property.Value.ToString());
                            paramName = (paramName.Any() ? paramName + splitWith : "") + property.Name;

                            jsonKeyValues[paramName] = property.Value.ToString();

                            if (jo.HasValues)
                            {
                                jsonKeyValues.AddRange(jo.ParseJsonProperties(paramName));
                            }
                        }
                    }
                }
                catch (Exception e)
                {
                    //throw;
                    Console.WriteLine("ParseJsonProperties Error");
                    Console.WriteLine(e);
                }
            } // End of ForEach

            paramName = currentParamName;
            return jsonKeyValues;
        }

        public static Dictionary<string, string> ParseObjectProperties(
            this object obj,
            string paramName = "",
            string splitWith = ".")
        {
            //20 09 29
            return obj.ToJObject().ParseJsonProperties(paramName, splitWith);
        }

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
                        var current = ((JObject) c).GetValue(key, StringComparison.OrdinalIgnoreCase);
                        if (current.IsNotNull()) return current;
                    }
                    else
                    {
                        var current = thisToken.Root.SelectToken($"$..{key}");
                        if (current.IsNotNull()) return current;
                    }
                }
            }

            return thisToken.Root.SelectToken($"$..{key}");
        }

        //public static JToken GetJObject(this JObject thisObj, string key)
        //{
        //    //https://stackoverflow.com/questions/35704390/possible-to-search-case-insensitive-with-jsonpath
        //    //https://stackoverflow.com/questions/49886411/json-net-jtoken-keys-are-case-sensitive
        //    if (thisObj.Type == JTokenType.Object)
        //    {
        //        try
        //        {
        //            var thisVal = thisObj.GetValue(key, StringComparison.OrdinalIgnoreCase);
        //            Console.WriteLine(thisVal.Type);
        //            return thisVal;

        //        }
        //        catch (Exception e)
        //        {
        //            Console.WriteLine(e);
        //        }
        //    }

        //    return thisObj.SelectToken($"$..{key}");

        //    //JToken value;

        //    //jtoken.TryGetValue(key, StringComparison.OrdinalIgnoreCase, out value);
        //    //return value;
        //}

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
            catch (Exception e)
            {
                Console.WriteLine("ToJson Error");
                Console.WriteLine(e);
                Console.WriteLine(obj);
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
            catch (Exception e)
            {
                Console.WriteLine("ToJsonNullIgnore Error");
                Console.WriteLine(e);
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