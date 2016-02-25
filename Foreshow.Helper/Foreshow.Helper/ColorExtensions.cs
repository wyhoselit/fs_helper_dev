namespace Foreshow.Helper
{
    #region

    using System;
    using System.Drawing;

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
            Color lowColor = low.GetColor();
            Color middleColor = middle.GetColor();
            Color highColor = high.GetColor();
            if (percentage < 50)
            {
                return lowColor.Interpolate(middleColor, percentage / 50.0).HtmlColor();
            }
            return middleColor.Interpolate(highColor, (percentage - 50) / 50.0).HtmlColor();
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
            Color lowColor = low.GetColor();
            Color highColor = high.GetColor();

            return lowColor.Interpolate(highColor, percentage / 100.0).HtmlColor();
        }

        public static Color Interpolate(this Color source, Color target, double percentToOne)
        {
            var r = (byte)(source.R + (target.R - source.R) * percentToOne);
            var g = (byte)(source.G + (target.G - source.G) * percentToOne);
            var b = (byte)(source.B + (target.B - source.B) * percentToOne);
            return Color.FromArgb(255, r, g, b);
        }
    }
}