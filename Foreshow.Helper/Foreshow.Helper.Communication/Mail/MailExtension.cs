using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Foreshow.Helper.Windows;

namespace Foreshow.Helper.Communication.Mail
{
    public static class MailExtension
    {
        public static Attachment[] ToAttachments(this IQueryable<string> filePaths)
        {
            return filePaths.ToList().ToAttachments();
        }
        public static Attachment[] ToAttachments(this IList<string> filePaths)
        {
            if (!filePaths.Any())
            {
                return null;
            }
            var attachments = new List<Attachment>();

            foreach (var filePath in filePaths)
            {
                if (File.Exists(filePath))
                {
                    var attachment = new Attachment(filePath, filePath.GetMimeMapping());
                    attachments.Add(attachment);
                }
            }
            return attachments.ToArray();
        }
    }
}
