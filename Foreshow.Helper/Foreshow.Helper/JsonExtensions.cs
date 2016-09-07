using System.IO;
using System.Reflection;
using System.Text;
using System.Xml;
using log4net;

namespace Foreshow.Helper
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Foreshow.Helper.Model;

    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using Newtonsoft.Json.Serialization;

    #endregion

    public static class JsonExtensions
    {

        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        // Make a string safe for JSON
        public static string ToSafeJson(this string sIn)
        {
            StringBuilder sbOut = new StringBuilder(sIn.Length);
            foreach (char ch in sIn)
            {
                if (Char.IsControl(ch) || ch == '\'')
                {
                    int ich = (int)ch;
                    sbOut.Append(@"\u" + ich.ToString("x4"));
                    continue;
                }
                else if (ch == '\"' || ch == '\\' || ch == '/')
                {
                    sbOut.Append('\\');
                }
                sbOut.Append(ch);
            }
            return sbOut.ToString();
        }

        public static string XmlToJson(this string xml)
        {
            //http://stackoverflow.com/questions/814001/convert-json-to-xml-or-xml-to-json
            //http://www.newtonsoft.com/json/help/html/ConvertingJSONandXML.htm
            //http://stackoverflow.com/questions/12037085/convert-xml-to-json-using-c-linq
            try
            {
                if (xml.IsEmpty()) return xml;

                XmlDocument doc = new XmlDocument();
                doc.LoadXml(xml);
                return JsonConvert.SerializeXmlNode(doc);

            }
            catch (Exception exp)
            {
                Logger.ErrorFormat("XmlToJson: SerializeXmlNode {0} ", xml);
                Logger.Error("XmlToJson: SerializeXmlNode Error", exp);
                return xml;
            }
        }
        public static string JsonToXml(this string json)
        {
            try
            {
                XmlDocument doc = (XmlDocument)JsonConvert.DeserializeXmlNode(json);
                return doc.OuterXml;

            }
            catch (Exception exp)
            {
                Logger.ErrorFormat("XmlToJson: DeserializeXmlNode {0} ", json);
                Logger.Error("XmlToJson: DeserializeXmlNode Error", exp);
                return json;
            }
        }

        public static string AsString(this XmlDocument xmlDoc)
        {
            //http://stackoverflow.com/questions/2407302/convert-xmldocument-to-string
            using (StringWriter sw = new StringWriter())
            {
                using (XmlTextWriter tx = new XmlTextWriter(sw))
                {
                    xmlDoc.WriteTo(tx);
                    string strXmlText = sw.ToString();
                    return strXmlText;
                }
            }
        }

        public static bool JsonCompare(this object obj, object other)
        {
            //http://stackoverflow.com/questions/10454519/best-way-to-compare-two-complex-object
            if (ReferenceEquals(obj, other)) return true;
            if (obj.IsNull() || other.IsNull()) return false;
            if (obj.GetType() != other.GetType()) return false;
            return obj.ToJson().Equals(other.ToJson());
        }

        public static T FromJson<T>(this string jsonString) 
        {
            try
            {
                JsonSerializerSettings settings = new JsonSerializerSettings
                                                      {
                                                          ContractResolver =
                                                              new CamelCasePropertyNamesContractResolver
                                                              ()
                                                      };
            //http://irisclasson.com/2012/09/07/stupid-question-39-why-cant-i-return-null-from-a-generic-method-and-what-should-i-return/
                return (jsonString.IsEmpty()) ? default(T) : JsonConvert.DeserializeObject<T>(jsonString, settings);
            }
            catch (Exception ex)
            {
                OperationStatus.CreateFromException("Json Deserialize Exception", ex);
                return default(T); 
                //return "Obj Type: {0}\nError: {1}\n".FormatString(jsonString , optStatus.ToJson());
            }
        }


        /// <summary>
        ///     Jsons to list.
        /// </summary>
        /// <param name="str">
        ///     The string.
        /// </param>
        /// <returns>
        ///     The <see cref="List" />.
        /// </returns>
        public static List<string> JsonToList(this string str)
        {
            return str.IsNull() ? new List<string>() : JsonConvert.DeserializeObject<List<string>>(str);
        }

        public static Dictionary<string, string> ParseJsonArray(
            this JProperty item,
            string paramName,
            string splitWith = ".")
        {
            Dictionary<string, string> jsonKeyValues = new Dictionary<string, string>(StringComparer.InvariantCultureIgnoreCase);

            JArray jArray = (JArray)item.Value;

            paramName = (paramName.Any() ? paramName + splitWith : "") + item.Name;
            
            jsonKeyValues.Add(paramName, item.Value.ToString());

            string currentParamName = paramName; //Need track where we are

            try
            {
                for (int i = 0; i < jArray.Count; i++)
                {
                    paramName = currentParamName;

                    paramName = paramName + "_" + i;

                    var value = jArray[i].ToString();

                    jsonKeyValues.Add(paramName, value.ToString());

                    if (value.Substring(0, 1) == "[")
                    {
                        //todo: problem
                    //http://stackoverflow.com/questions/18242429/how-to-deserialize-json-data
                        //List<string[]> data = JsonConvert.DeserializeObject<List<string[]>>(jsonString);
                       continue;
                    }

                    JObject jo = new JObject();
                    jo = JObject.Parse(value);
                    IEnumerable<JProperty> jArrayEnum = jo.Properties();

                    foreach (JProperty jaItem in jArrayEnum)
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
                                    JObject joObject = new JObject();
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
            catch (Exception ex)
            {
                throw;
            }

            return jsonKeyValues;
        }

        public static Dictionary<string, string> ParseJsonKeyValue(this JProperty item, string paramName)
        {
            Dictionary<string, string> jsonKeyValues = new Dictionary<string, string>(StringComparer.InvariantCultureIgnoreCase)
                                                           {
                                                               {
                                                                   paramName,
                                                                   item.Value.ToString()
                                                               }
                                                           };

            return jsonKeyValues;
        }

        public static Dictionary<string, string> ParseObjectProperties(
            this object obj,
            string paramName = "",
            string splitWith = ".")
        {
            return obj.ToJObject().ParseJsonProperties(paramName, splitWith);
        }

        public static Dictionary<string, string> ParseJsonProperties(
            this string jsonString,
            string paramName = "",
            string splitWith = ".")
        {
            //if (jsonString.StartsWith("{"))
                return jsonString.FromJson<JObject>().ParseJsonProperties(paramName, splitWith);
   
            //if (jsonString.StartsWith("["))
            //{
            //    var jArray = JArray.Parse(jsonString);
            //    foreach (var VARIABLE in jArray)
            //    {
                    
            //    }
            //}
        }

        public static Dictionary<string, string> ParseJsonProperties(
            this JObject jObject,
            string paramName = "",
            string splitWith = ".")
        {
            Dictionary<string, string> jsonKeyValues = new Dictionary<string, string>(StringComparer.InvariantCultureIgnoreCase);

            //https://adevelopersnotes.wordpress.com/2013/11/10/parsing-json-to-key-value-pairs-with-json-net/
            IEnumerable<JProperty> jObject_Properties = jObject.Properties();

            // Build list of valid property and object types
            JTokenType[] validPropertyValueTypes =
                {
                    JTokenType.String, JTokenType.Integer, JTokenType.Float,
                    JTokenType.Boolean, JTokenType.Null, JTokenType.Date,
                    JTokenType.Bytes, JTokenType.Guid, JTokenType.Uri,
                    JTokenType.TimeSpan
                };
            List<JTokenType> propertyTypes = new List<JTokenType>(validPropertyValueTypes);

            JTokenType[] validObjectTypes = { JTokenType.String, JTokenType.Array, JTokenType.Object };
            List<JTokenType> objectTypes = new List<JTokenType>(validObjectTypes);

            string currentParamName = paramName; //Need to track where we are.

            foreach (JProperty property in jObject_Properties)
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
                            JObject jo = new JObject();
                            jo = JObject.Parse(property.Value.ToString());
                            paramName = (paramName.Any() ? paramName + splitWith : "") + property.Name;

                            jsonKeyValues.Add(paramName, property.Value.ToString());

                            if (jo.HasValues)
                            {
                                jsonKeyValues.AddRange(jo.ParseJsonProperties(paramName));
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    //throw;
                }
            } // End of ForEach

            paramName = currentParamName;
            return jsonKeyValues;
        }

        /// <summary>
        ///     To the formatting.
        /// </summary>
        /// <param name="value">
        ///     The value.
        /// </param>
        /// <returns>
        ///     The <see cref="Formatting" />.
        /// </returns>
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

        public static object[] To1DArray(this string jsonObject)
        {
            return jsonObject.ToJObject().Properties().Select(v => v.Value.ToString()).ToArray();
        }
        public static JObject ToJObject(this string valString)
        {
            try
            {
                return JObject.Parse(valString);
            }
            catch (Exception exp)
            {

                throw new ArgumentOutOfRangeException(
                    valString.ToJsonNullIgnore() + " cannot convert to JObject."
                    , exp);
            }
        }

        public static JObject ToJObject(this object obj)
        {
            try
            {
                return JObject.FromObject(obj);
            }
            catch (Exception exp)
            {
                
                throw new ArgumentOutOfRangeException(
                    obj.ToJsonNullIgnore()+" cannot convert to JObject."
                    ,exp);
            }
        }
        /// <summary>
        ///     To the json.
        /// </summary>
        /// <param name="obj">
        ///     The object.
        /// </param>
        /// <param name="format">
        ///     The format.
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string ToJson(this object obj, JsonFormatting format = JsonFormatting.None)
        {
            try
            {
                JsonSerializerSettings settings = new JsonSerializerSettings
                                                      {
                                                          ContractResolver =
                                                              new CamelCasePropertyNamesContractResolver
                                                              ()
                                                      };

                return obj.IsNull() ? string.Empty : JsonConvert.SerializeObject(obj, format.ToFormatting(), settings);
            }
            catch (Exception ex)
            {
                var optStatus = OperationStatus.CreateFromException("Json Serialize Exception", ex);
                return "Obj Type: {0}\nError: {1}\n".FormatString(obj.GetType().Name, optStatus.ToJson());
            }
        }

        public static string ToJsonNullIgnore(this object obj, JsonFormatting format = JsonFormatting.None)
        {
            try
            {
                //http://stackoverflow.com/questions/6507889/how-to-ignore-a-property-in-class-if-null-using-json-net
                JsonSerializerSettings settings = new JsonSerializerSettings();
                settings.NullValueHandling = NullValueHandling.Ignore;
                settings.Formatting = format.ToFormatting();
                settings.ContractResolver = new CamelCasePropertyNamesContractResolver();

                return obj.IsNull() ? string.Empty : JsonConvert.SerializeObject(obj, settings);
            }
            catch (Exception ex)
            {
                var optStatus = OperationStatus.CreateFromException("Json Serialize Exception", ex);

                return "Obj Type: {0}\nError: {1}\n".FormatString(obj.GetType().Name, ex.Message);
            }
        }

        public static NullValueHandling ToNullValueHandling(this JsonNullValueHandling value)
        {
            switch (value)
            {
                case JsonNullValueHandling.Ignore:
                    return NullValueHandling.Ignore;

                case JsonNullValueHandling.Include:
                default:
                    return NullValueHandling.Include;
            }
        }
    }
}