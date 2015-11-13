using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace Foreshow.Helper.Tests
{
    using Foreshow.Helper.Model;

    [TestClass()]
    public class ObjectExtensionsTests
    {
        [TestMethod()]
        public void GetPropertiesTests()
        {
            
            var properties = new OperationStatus().GetProperties();
            foreach (var property in properties)
            {
                Console.WriteLine("{0}: {1}", property.Name, property.GetType().BaseType);
            }
        }

        [TestMethod()]
        public void PropertiesToStringTest()
        {
            var optStatus = new OperationStatus().PropertiesToString();
            Console.WriteLine(optStatus);
            Console.WriteLine(new OperationStatus().ToJson());
        }
    }
}
