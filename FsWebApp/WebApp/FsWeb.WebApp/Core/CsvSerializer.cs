using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Foreshow.Helper;
using log4net;
using Nancy;
using Nancy.IO;
using Newtonsoft.Json.Linq;

namespace fsWeb.WebApp.Core
{
    public class CsvSerializer : ISerializer
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        //http://www.philliphaydon.com/2013/05/20/nancyfx-revisiting-content-negotiation-and-apis-part-3/
        public bool CanSerialize(string contentType)
        {
            //The CanSerialize method is very important, in the CsvProcessor we will invoke all serializers until we find one that can handle serializing the content for the requested processor.
            return IsCsvType(contentType);
        }

        public void Serialize<TModel>(string contentType, TModel model, Stream outputStream)
        {
            try
            {
                var token = JToken.Parse(model.ToJson());
                if(token is JArray)
                {
                    using (var writer = new StreamWriter(new UnclosableStreamWrapper(outputStream)))
                    {
                       //https://github.com/ServiceStack/ServiceStack.Text
                        ServiceStack.Text.CsvSerializer.SerializeToWriter(model, writer);
                    }

                } else if(token is JObject)
                {
                    var csvData = model.ToJson().ToNestJsonObjectCsv();

                    using (var writer = new StreamWriter(new UnclosableStreamWrapper(outputStream)))
                    {
                        writer.Write(csvData);
                        //writer.Flush();
                       
                        //ServiceStack.Text.CsvSerializer.SerializeToWriter(csvData, writer);
                    }
                }

                
            }
            catch (Exception exp)
            {
                Logger.Error("CSv Serialize Error", exp);
            }
        }

        public IEnumerable<string> Extensions
        {
            get { yield return "csv"; }
        }

        private static bool IsCsvType(string contentType)
        {
            if (contentType.IsEmpty()) return false;
            var contentMimeType = contentType.Split(';')[0];
            return contentMimeType.Equals("text/csv", StringComparison.InvariantCultureIgnoreCase) ||
                   contentMimeType.StartsWith("text/csv", StringComparison.InvariantCultureIgnoreCase);
        }
    }
}