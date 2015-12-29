using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nancy.Asp.Net.Host.Tutorial
{
    public class HelloModule : NancyModule
    {
        public HelloModule()
        {
            Get["/"] = parameter => "Hello World";
        }
    }
}