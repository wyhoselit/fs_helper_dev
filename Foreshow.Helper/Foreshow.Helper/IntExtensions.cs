namespace Foreshow.Helper
{
    public static class IntExtensions
    {
        public static double Percent(this int input, int total)
        {
            return (double) (input) / total;
        }

    }
}
