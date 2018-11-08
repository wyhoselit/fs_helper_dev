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
        [TestMethod()]
        public void CreateDataShapedObjectCombileTest()
        {
            var lines = new List<Line>();
            lines.Add(new Line() { Id = 1, Name = "One", Age = 25 });
            lines.Add(new Line() { Id = 2, Age = 35 });
            lines.Add(new Line() { Id = 3, Name = "Three" });

            foreach (var line in lines)
            {
                var range = line.CreateDataShapedObject("Name", "Ag","Id+Name", "Name Ag");

                Console.WriteLine(range.ToJson());
            }

        }
        [TestMethod()]
        public void CreateDataShapedObjectTest()
        {
            var lines = new List<Line>();
            lines.Add(new Line() { Id = 1, Name = "One", Age = 25 });
            lines.Add(new Line() { Id = 2, Age = 35 });
            lines.Add(new Line() { Id = 3, Name = "Three" });

            foreach (var line in lines)
            {
                var range = line.CreateDataShapedObject("Name", "Ag");

                Console.WriteLine(range.ToJson());
            }
            
        }
        class Line
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public int Age { get; set; }
        }

    }
}
