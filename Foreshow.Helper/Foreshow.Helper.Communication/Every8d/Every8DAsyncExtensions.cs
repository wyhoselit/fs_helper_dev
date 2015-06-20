using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Foreshow.Helper.Communication.Every8d
{
    public static class Every8DAsyncExtensions
    {
        public static Task SendSmsAsync(this Every8DAccesser every8DAccesser,
            string subject, string content,
            string mobile, string sendTime = "")
        {
            return Task.Run(() =>
                every8DAccesser.SendSms(subject, content
                    , mobile, sendTime)
                );
        }
    }
}
