using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;
using Nancy;

namespace fsWeb.WebApp.Core
{
    //http://www.philliphaydon.com/2013/05/20/nancyfx-revisiting-content-negotiation-and-apis-part-3/
//    CsvProcessor
//CsvSerializer
//CsvResponse
//The CsvProcessor takes the request, checks to see if it can handle the request, and if it can, it uses the CsvSerializer to process the request and return a CsvResponse
    public class CsvResponse<TModel> : Response
    {
        public CsvResponse(TModel model, ISerializer serializer)
        {
            if(serializer == null)
            {
                throw new InvalidOperationException("CSV Serializer not set");
            }
            this.Contents = GetJsonContents(model, serializer);

            this.ContentType = "text/csv";
            this.StatusCode = HttpStatusCode.OK;

        }

        private Action<Stream> GetJsonContents(TModel model, ISerializer serializer)
        {
            return stream => serializer.Serialize("text/csv",model, stream);
        }
    }

    public class CsvResponse : CsvResponse<object>
    {
        public CsvResponse(object model, ISerializer serializer)
            :base(model, serializer)
        {
            
        }
    }
}
