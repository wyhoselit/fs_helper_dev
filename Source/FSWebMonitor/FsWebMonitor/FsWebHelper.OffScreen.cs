using System;
using System.IO;
using FSPSHelper.Helper;

namespace FSWebMonitor
{
    public partial class FsWebHelper
    {
        public void SaveScreenshot(string filename, string folder = null)
        {
            SaveScreenshot(filename ,new { folder});
        }

        public void SaveScreenshot(string filename, object setting = null)
        {
            try
            {
                var thisSetting = setting.ToJObject();
                var folder = thisSetting.GetJToken("folder")?.ToString() ?? Path.GetTempPath();
                
                if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
                //11.05.21 11 bug fixed for filename invalid
                filename = filename.Split(Path.GetInvalidFileNameChars()).JoinFormat("_", "");
                if (!Path.GetExtension(filename).Match("png"))
                {
                    filename = $"{filename}.png";
                }
                var currentTime = DateTime.Now;

                filename = filename.Replace("[datetime]", currentTime.ToString("yy-MM-dd-HHmm"));
                filename = filename.Replace("[date]", currentTime.ToString("yy-MM-dd"));
                filename = filename.Replace("yyyy", currentTime.ToString("yyyy"));
                filename = filename.Replace("MM", currentTime.ToString("MM"));
                filename = filename.Replace("dd", currentTime.ToString("dd"));
                filename = filename.Replace("M", currentTime.ToString("M"));
                filename = filename.Replace("d", currentTime.ToString("d"));

                filename = filename.Replace("HH",currentTime.ToString("HH"));
                filename = filename.Replace("mm", currentTime.ToString("mm"));
                filename = filename.Replace("ss", currentTime.ToString("ss"));
                var addDatetime = thisSetting.GetJToken("addDatetime")?.ToObject<bool>()?? true;
                if (addDatetime)
                {
                    filename = $"{Path.GetFileNameWithoutExtension(filename)}_{currentTime.ToString("yy-MM-dd-HHmm")}{Path.GetExtension(filename)}";
                }

                foreach (var c in Path.GetInvalidFileNameChars()) filename = filename.Replace(c, '_');
                using (var task = Page.ScreenshotAsync().Result)
                {
                    var sPath = Path.Combine(folder, filename);
                    task.Save(sPath);
                    //task.Result.Dispose();
                    Console.WriteLine($"SaveScreenshot: Save to {sPath}");
                }

                ;
                //task.ContinueWith(x =>
                //{

                //}, TaskScheduler.Default);

                //var task = Page.ScreenshotAsync();
                //task.ContinueWith(x =>
                //{
                //    var sPath = Path.Combine(folder, filename);
                //    task.Result.Save(sPath);
                //    task.Result.Dispose();
                //    Console.WriteLine($"SaveScreenshotAsync: Save to {sPath}");
                //}, TaskScheduler.Default);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }
    }
}