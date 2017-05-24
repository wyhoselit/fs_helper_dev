using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;
using Nancy;
using Nancy.Json;
using Nancy.Responses;
using Nancy.Responses.Negotiation;

namespace FsWeb.WebApp.Helpers.Extensions
{
    public static class NegotiateExtensions
    {
        public static Negotiator ForJson(this Negotiator negotiator, object model)
        {
            //https://github.com/NancyFx/Nancy/blob/master/src/Nancy/NegotiatorExtensions.cs
            //https://kknews.cc/other/x5egro8.html
            //http://stackoverflow.com/questions/24112091/automatic-content-negotation-when-assigning-to-response

            return negotiator.WithMediaRangeModel(MediaRange.FromString("application/json"), model);
            //var t =  negotiator
            //    .WithAllowedMediaRange(MediaRange.FromString("application/json"))
            //    .WithModel(model);
            //return t;

            //http://stackoverflow.com/questions/12584986/how-to-fix-circular-reference-error-when-dealing-with-json

        }

        public static Negotiator ForXml(this Negotiator negotiator, object model)
        {
            return negotiator.WithMediaRangeModel(MediaRange.FromString("application/xml"), model);
        }
        public static Negotiator ForCsv(this Negotiator negotiator, object model)
        {
            return negotiator.WithMediaRangeModel(MediaRange.FromString("application/csv"), model);
        }
        public static Negotiator OrPartial(this Negotiator negotiator, object model)
        {
            return negotiator
                        .ForJson(model)
                        .ForXml(model);

            //return returnValue;
            //.ForCsv(model);
        }
    }
}
