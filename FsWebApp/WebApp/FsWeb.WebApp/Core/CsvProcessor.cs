using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nancy;
using Nancy.Responses.Negotiation;

namespace fsWeb.WebApp.Core
{
    //http://www.philliphaydon.com/2013/05/20/nancyfx-revisiting-content-negotiation-and-apis-part-3/
    public class CsvProcessor: IResponseProcessor
    {

//        The Constructor simply works out which serializer it requires.

//ExtensionMapping specifies which extension can be used on a request to call the processor.i.e if you can't pass in accepts headers, you can end the url with .csv and the processor will be invoked!

//CanProcess checks to see if the request can be processed.

//Lastly Process simply processes the request.

        private readonly ISerializer serializer;
        private static readonly IEnumerable<Tuple<string, MediaRange>> extensionMappings = new[]
        {
            new Tuple<string, MediaRange>("csv",  MediaRange.FromString("text/csv")),
        };

        public CsvProcessor(IEnumerable<ISerializer> serializers )
        {
            this.serializer = serializers.FirstOrDefault(x => x.CanSerialize("text/csv"));
        }
         
        public ProcessorMatch CanProcess(MediaRange requestedMediaRange, dynamic model, NancyContext context)
        {
            if (requestedMediaRange.Matches("text/csv"))
            {
                return new ProcessorMatch
                {
                    ModelResult = MatchResult.DontCare,
                    RequestedContentTypeResult = MatchResult.ExactMatch
                };
            }
            return new ProcessorMatch
            {
                ModelResult = MatchResult.DontCare,
                RequestedContentTypeResult = MatchResult.NoMatch
            };
        }

        public Response Process(MediaRange requestedMediaRange, dynamic model, NancyContext context)
        {
            return new CsvResponse(model,serializer);
        }

        public IEnumerable<Tuple<string, MediaRange>> ExtensionMappings => extensionMappings;
    }
}
