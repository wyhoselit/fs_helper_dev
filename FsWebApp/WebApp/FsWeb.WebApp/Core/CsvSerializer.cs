using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;
using Nancy;
using Nancy.IO;

namespace fsWeb.WebApp.Core
{
    public class CsvSerializer : ISerializer
    {
        //http://www.philliphaydon.com/2013/05/20/nancyfx-revisiting-content-negotiation-and-apis-part-3/
        public bool CanSerialize(string contentType)
        {
            //The CanSerialize method is very important, in the CsvProcessor we will invoke all serializers until we find one that can handle serializing the content for the requested processor.
            return IsCsvType(contentType);
        }

        private static bool IsCsvType(string contentType)
        {
            if (contentType.IsEmpty()) return false;
            var contentMimeType = contentType.Split(';')[0];
            return contentMimeType.Equals("text/csv", StringComparison.InvariantCultureIgnoreCase) ||
                contentMimeType.StartsWith("text/csv", StringComparison.InvariantCultureIgnoreCase);
        }

        public void Serialize<TModel>(string contentType, TModel model, Stream outputStream)
        {
            using( var writer = new StreamWriter(new UnclosableStreamWrapper(outputStream)))
            {
                //https://github.com/ServiceStack/ServiceStack.Text
                ServiceStack.Text.CsvSerializer.SerializeToWriter(model,writer);
            }
        }

        public IEnumerable<string> Extensions { get { yield return "csv"; } }
    }
}
