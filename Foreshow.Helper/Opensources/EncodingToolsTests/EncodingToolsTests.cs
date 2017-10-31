using Microsoft.VisualStudio.TestTools.UnitTesting;
using href.Utils;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace href.Utils.Tests
{
    [TestClass()]
    public class EncodingToolsTests
    {
        [TestMethod()]
        public void GetMostEfficientEncodingTest()
        {

            Console.WriteLine("Big5 Reading");
            var big5DefaultText = File.ReadAllText("big5.txt",Encoding.Default);
            var regex = Regex.Matches(big5DefaultText, "�");
            Console.WriteLine($"{big5DefaultText}: number of match {regex.Count}");

            var big5Text = File.ReadAllText("big5.txt");
            regex = Regex.Matches(big5Text, "�");
            Console.WriteLine($"{big5Text}: number of match {regex.Count}");

            big5Text = File.ReadAllText("big5.txt",Encoding.UTF8);
            regex = Regex.Matches(big5Text, "�");
            Console.WriteLine($"{big5Text}: number of match {regex.Count}");

            var utf8Test = File.ReadAllText("utf8.txt");
            regex = Regex.Matches(utf8Test, "�");
            Console.WriteLine($"{utf8Test}: number of match {regex.Count}");

            utf8Test = File.ReadAllText("utf8.txt",Encoding.Default);
            regex = Regex.Matches(utf8Test, "�");
            Console.WriteLine($"{utf8Test}: number of match {regex.Count}");

            Encoding encForStream = EncodingTools.GetMostEfficientEncodingForStream(big5DefaultText);
            Encoding encForMime = EncodingTools.GetMostEfficientEncoding(big5DefaultText);
            
            Console.WriteLine($"encForStream: {encForStream.EncodingName}/ {encForStream.BodyName}");
            Console.WriteLine($"encForMime: {encForMime.EncodingName}/{encForMime.BodyName}");
            

            Console.WriteLine($"Encoding.UTF8.GetString(Convert->{encForStream.BodyName}.GetBytes(): {Encoding.UTF8.GetString(Encoding.Convert(encForStream, Encoding.UTF8, encForStream.GetBytes(big5DefaultText)))}");

            Console.WriteLine($"Encoding.UTF8.GetString(Convert->{encForMime.BodyName}.GetBytes(): {Encoding.UTF8.GetString(Encoding.Convert(encForMime, Encoding.UTF8, encForMime.GetBytes(big5DefaultText)))}");

        }
    }
}