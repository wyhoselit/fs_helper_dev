using System;
using System.Drawing;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace Foreshow.Helper
{
    #region

    

    #endregion

    public static class ColorExtensions
    {
        /// <summary>
        ///     The html color.
        /// </summary>
        /// <param name="color">
        ///     The color.
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string HtmlColor(this Color color)
        {
            try
            {
                //http://www.hexcolortool.com
                //http://stackoverflow.com/questions/2395438/convert-system-drawing-color-to-rgb-and-hex-value
                return ColorTranslator.ToHtml(Color.FromArgb(color.ToArgb()));
                //return string.Format("{0:x6}", color.ToArgb());

                //return ColorTranslator.ToHtml(color);
            }
            catch (Exception)
            {
                return color.ToString();
            }
        }

        public static string GetBlendedColor(this double currentValue,
            double highest,
            string low,
            string middle,
            string high)
        {
            return currentValue.Percent(highest).GetBlendedColor(low, middle, high);
        }

        public static Color GetColor(this string color)
        {
            return (color.StartsWith("#")) ? ColorTranslator.FromHtml(color) : Color.FromName(color);
        }

        public static string GetBlendedColor(this double percentage, string low, string middle, string high)
        {
            //http://stackoverflow.com/questions/6394304/algorithm-how-do-i-fade-from-red-to-green-via-yellow-using-rgb-values
            var lowColor = low.GetColor();
            var middleColor = middle.GetColor();
            var highColor = high.GetColor();
            if (percentage < 50)
            {
                return lowColor.Interpolate(middleColor, percentage/50.0).HtmlColor();
            }
            return middleColor.Interpolate(highColor, (percentage - 50)/50.0).HtmlColor();
        }

        public static string GetBlendedColor(this double currentValue,
            double highest,
            string low,
            string high)
        {
            return currentValue.Percent(highest).GetBlendedColor(low, high);
        }

        public static string GetBlendedColor(this double percentage, string low, string high)
        {
            //http://stackoverflow.com/questions/6394304/algorithm-how-do-i-fade-from-red-to-green-via-yellow-using-rgb-values
            var lowColor = low.GetColor();
            var highColor = high.GetColor();

            return lowColor.Interpolate(highColor, percentage/100.0).HtmlColor();
        }

        public static Color Interpolate(this Color source, Color target, double percentToOne)
        {
            var r = (byte) (source.R + (target.R - source.R)*percentToOne);
            var g = (byte) (source.G + (target.G - source.G)*percentToOne);
            var b = (byte) (source.B + (target.B - source.B)*percentToOne);
            return Color.FromArgb(255, r, g, b);
        }

        public static Color ToInvertColor(this Color color)
        {
            if (color.IsNull()) return Color.FromArgb(0, 0, 0);
            return Color.FromArgb((byte) ~color.R, (byte) ~color.G, (byte) ~color.B);
        }

        public static string ToInvertColor(this string hexColor)
        {
            if (hexColor.IsNull()) return Color.FromArgb(0, 0, 0).HtmlColor();

            return hexColor.GetColor().ToInvertColor().HtmlColor();
        }

        public static Color ToIdealTextColor(this Color bgColor, 
            Color txColor, 
            double nThreshold = 105)
        {
            //http://www.codeproject.com/Articles/16565/Determining-Ideal-Text-Color-Based-on-Specified-Ba
            if (txColor.IsNull()) txColor = Color.Black;
            int bgDelta = Convert.ToInt32((bgColor.R * 0.299) + (bgColor.G * 0.587) +
                                  (bgColor.B * 0.114));
            Color foreColor = (255 - bgDelta < nThreshold) ? txColor : txColor.ToInvertColor();
            return foreColor;
        }

        public static string ToIdealTextColor(this string bgColor, string txColor ="", double nThreshold = 105)
        {
            if (txColor.IsEmpty()) txColor = Color.Black.HtmlColor();
            if (bgColor.IsEmpty()) return txColor;
            return bgColor.GetColor()
                .ToIdealTextColor(txColor.GetColor(), nThreshold)
                .HtmlColor();
            
        }

        ////Modified from http://snipplr.com/view/13358/
        ////http://jacobmsaylor.com/?p=1250
        //private static Color ToHexToColor(this string hexColor)
        //{
        //    //Remove # if present
        //    if (hexColor.IndexOf('#') != -1)
        //        hexColor = hexColor.Replace("#", "");

        //    byte red = 0;
        //    byte green = 0;
        //    byte blue = 0;

        //    if (hexColor.Length == 8)
        //    {
        //        //We need to remove the preceding FF
        //        hexColor = hexColor.Substring(2);
        //    }

        //    if (hexColor.Length == 6)
        //    {
        //        //#RRGGBB
        //        red = byte.Parse(hexColor.Substring(0, 2), NumberStyles.AllowHexSpecifier);
        //        green = byte.Parse(hexColor.Substring(2, 2), NumberStyles.AllowHexSpecifier);
        //        blue = byte.Parse(hexColor.Substring(4, 2), NumberStyles.AllowHexSpecifier);
        //    }
        //    else if (hexColor.Length == 3)
        //    {
        //        //#RGB
        //        red = byte.Parse(hexColor[0] + hexColor[0], NumberStyles.AllowHexSpecifier);
        //        green = byte.Parse(hexColor[1] + hexColor[1], NumberStyles.AllowHexSpecifier);
        //        blue = byte.Parse(hexColor[2] + hexColor[2], NumberStyles.AllowHexSpecifier);
        //    }

        //    return Color.FromArgb(red, green, blue);
        //}
    }
}