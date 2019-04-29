using Microsoft.VisualStudio.TestTools.UnitTesting;
using FsWeb.WebApp.Helpers.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FsDashboard.Model.ViewModel;

namespace FsWeb.WebApp.Helpers.Extensions.Tests
{
    [TestClass()]
    public class FsHealthStateViewExtensionsTests
    {
        [TestMethod()]
        public void ConvertCaseTest()
        {
            var title = "a0-wq-t2 epa int";
            var config = new ApiRequestConfig
            {
                ConvertCase = "title"
            };

            Console.WriteLine($"{title} {config.ConvertCase} = {title.ConvertCase(config)} ");
            config.ConvertCase = "t";
            Console.WriteLine($"{title} {config.ConvertCase} = {title.ConvertCase(config)} ");

            config.ConvertCase = "lower";
            Console.WriteLine($"{title} {config.ConvertCase} = {title.ConvertCase(config)} ");

            config.ConvertCase = "l";
            Console.WriteLine($"{title} {config.ConvertCase} = {title.ConvertCase(config)} ");

            config.ConvertCase = "upper";
            Console.WriteLine($"{title} {config.ConvertCase} = {title.ConvertCase(config)} ");

            config.ConvertCase = "u";
            Console.WriteLine($"{title} {config.ConvertCase} = {title.ConvertCase(config)} ");

            config.ConvertCase = "u";
            Console.WriteLine($" {config.ConvertCase} = {"".ConvertCase(config)} ");

        }
    }
}