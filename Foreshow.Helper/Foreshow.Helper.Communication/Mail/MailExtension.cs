#region

using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Mail;

#endregion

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
            var attachments = new List<Attachment>();
            if (!filePaths.Any())
            {
                return attachments.ToArray();
            }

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