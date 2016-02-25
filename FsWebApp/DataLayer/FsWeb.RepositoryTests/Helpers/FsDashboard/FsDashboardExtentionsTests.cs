using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FsWeb.Repository.Helpers.FsDashboard;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace FsWeb.Repository.Helpers.FsDashboard.Tests
{
    using System.Drawing;

    using Foreshow.Helper;

    [TestClass()]
    public class FsDashboardExtentionsTests
    {
        [TestMethod()]
        public void InterpolateTest()
        {
            double low = 0;
            double high = 100;
            for (var i = low; i <= high; i += 10)
            {
                //var color = Color.Red.Interpolate(Color.Green, i );
                //var color = IntToColor(i);
                //double thisPercent = i / high*100;
                //var color = GetBlendedColor(thisPercent, Color.Green,Color.Yellow,Color.Red);

                Console.WriteLine(i + " Color : " +i.GetBlendedColor(high,
                    Color.Green.Name,Color.Yellow.Name,Color.Red.Name));
                Console.WriteLine(i.Percent(high) + " Color : " + i.GetBlendedColor(high,
                    Color.Green.Name, Color.Red.Name));

                //var gColor = GetBlendedColor(i);
                //Console.WriteLine(gColor.Name);
            }

        }

        public Color GetBlendedColor(double percentage, Color lowColor, Color middleColor, Color highColor)
        {
            if (percentage < 50)
            {
                return lowColor.Interpolate(middleColor, percentage / 50.0);
                
                    //return Interpolate(Color.Red, Color.Yellow, percentage / 50.0);
            }
            return middleColor.Interpolate(highColor, (percentage -50) / 50.0);
            //return Interpolate(Color.Yellow, Color.Green, (percentage - 50) / 50.0);
        }

        private Color Interpolate(Color color1, Color color2, double fraction)
        {
            double r = Interpolate(color1.R, color2.R, fraction);
            double g = Interpolate(color1.G, color2.G, fraction);
            double b = Interpolate(color1.B, color2.B, fraction);
            return Color.FromArgb((int)Math.Round(r), (int)Math.Round(g), (int)Math.Round(b));
        }

        private double Interpolate(double d1, double d2, double fraction)
        {
            return d1 + (d2 - d1) * fraction;
        }

        Color[] colors = new Color[] { Color.Black, Color.Blue, Color.Cyan, Color.Green, Color.Yellow, Color.Orange, Color.Red, Color.White, Color.Transparent };
        public Color IntToColor(int i)
        {
            float scaled = (float)(i + 148) / 158 * 7;
            Color color0 = colors[(int)scaled];
            Color color1 = colors[(int)scaled + 1];
            float fraction = scaled - (int)scaled;
            Color result = Color.FromArgb(255,
                (byte)((1 - fraction) * (float)color0.R + fraction * (float)color1.R),
                 (byte)((1 - fraction) * (float)color0.G + fraction * (float)color1.G),
                 (byte)((1 - fraction) * (float)color0.B + fraction * (float)color1.B)
                );
            return result;
        }

        [TestMethod()]
        public void HtmlColorTest()
        {
            Console.WriteLine(Color.LimeGreen.HtmlColor());
            Console.WriteLine(Color.MediumVioletRed.HtmlColor());
            Console.WriteLine(Color.DarkOrange.HtmlColor());
            Console.WriteLine(Color.Gray.HtmlColor());
            Console.WriteLine(Color.DodgerBlue.HtmlColor());
            Console.WriteLine(Color.Crimson.HtmlColor());

        }

        [TestMethod()]
        public void AgeFIlterTest()
        {
            
            var checktime = DateTime.Now.AddHours(-3);

            Assert.AreEqual(false, checktime.AgeFilter("1:0"));
            Assert.AreEqual(true, checktime.AgeFilter("3:1"));

            Assert.AreEqual(false, checktime.AgeFilter("-1.0:10"));
        }



    }
}
