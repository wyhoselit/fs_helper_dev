// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MailExtension.cs" company="">
//   
// </copyright>
// <summary>
//   The mail extension.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Communication.Mail
{
    #region

    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Net.Mail;

    #endregion

    /// <summary>
    /// The mail extension.
    /// </summary>
    public static class MailExtension
    {
        /// <summary>
        /// The to attachments.
        /// </summary>
        /// <param name="filePaths">
        /// The file paths.
        /// </param>
        /// <returns>
        /// The <see cref="Attachment[]"/>.
        /// </returns>
        public static Attachment[] ToAttachments(this IQueryable<string> filePaths)
        {
            return filePaths.ToList().ToAttachments();
        }

        /// <summary>
        /// The to attachments.
        /// </summary>
        /// <param name="filePaths">
        /// The file paths.
        /// </param>
        /// <returns>
        /// The <see cref="Attachment[]"/>.
        /// </returns>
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