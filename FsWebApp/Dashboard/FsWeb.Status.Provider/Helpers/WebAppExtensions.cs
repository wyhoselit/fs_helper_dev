namespace FsWeb.Status.Provider.Helpers
{
    public static class WebAppExtensions
    {
        public static string GetQuery(this string url)
        {
            if (!url.Contains("?"))
            {
                return string.Empty;
            }
            return url.Substring(url.IndexOf("?") + 1);
        }

        public static string GetUrl(this string url)
        {
            if (!url.Contains("?"))
            {
                return url;
            }

            return url.Substring(0, url.IndexOf("?"));
        }
    }
}