using Microsoft.VisualStudio.TestTools.UnitTesting;
using Foreshow.Helper.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Foreshow.Helper.Model.Tests
{
    [TestClass()]
    public class DateRangeTests
    {
        [TestMethod()]
        public void ToStringAllValueTest()
        {
            var dateRange = DateRange.StartFrom(DateTime.Now.AddMinutes(-5));
            dateRange.End = DateTime.Now;

            Console.WriteLine($"dateRange: {dateRange}");

            Console.WriteLine("ToRelativeShortString" + dateRange.Start?.ToRelativeShortString());

            Console.WriteLine("ToRelativeDateString" + dateRange.Start?.ToRelativeDateString());
        }
        [TestMethod()]
        public void ToStringStartNullValueTest()
        {
            var dateRange = DateRange.EndTo(DateTime.Now);
            //dateRange.End = DateTime.Now;

            Console.WriteLine($"dateRange: {dateRange}");
        }
        [TestMethod()]
        public void ToStringEndNullValueTest()
        {
            var dateRange = DateRange.StartFrom(DateTime.Now.AddMinutes(-5));
            //dateRange.End = DateTime.Now;

            Console.WriteLine($"dateRange: {dateRange}");
        }

        [TestMethod()]
        public void CheckDateRange()
        {
            var dateRange = DateRange.StartFrom(DateTime.Now.AddMinutes(-5));
            dateRange.End = DateTime.Now;
            //dateRange.End = DateTime.Now;

            Console.WriteLine($"dateRange: {dateRange}");
            DateTime thisDateTime= DateTime.MinValue; ;

            Console.WriteLine($"date total sec: {dateRange.RangeTimeSpan.TotalSeconds}");
            Console.WriteLine($"date total sec: {(DateRange.Range(DateTime.Now, DateTime.Now.AddMinutes(-5))).RangeTimeSpan.TotalSeconds}");
            Console.WriteLine($"date total sec: {(DateRange.Range(thisDateTime, DateTime.Now)).RangeTimeSpan.TotalSeconds}");

            Console.WriteLine($"date total sec: {(DateRange.EndTo(DateTime.Now)).RangeTimeSpan.TotalSeconds}");
            Console.WriteLine($"date total sec: {(DateRange.StartFrom(DateTime.Now)).RangeTimeSpan.TotalSeconds}");

        }
    }
}