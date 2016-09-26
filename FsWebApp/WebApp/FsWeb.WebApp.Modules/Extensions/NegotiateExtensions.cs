using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nancy;
using Nancy.Responses.Negotiation;

namespace FsWeb.WebApp.Modules.Extensions
{
    public static class NegotiateExtensions
    {
        public static Negotiator ForJson(this Negotiator negotiator, object model)
        {
            return negotiator.WithMediaRangeModel(MediaRange.FromString("application/json"), model);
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
                        //.ForCsv(model);
        }

    }
}
