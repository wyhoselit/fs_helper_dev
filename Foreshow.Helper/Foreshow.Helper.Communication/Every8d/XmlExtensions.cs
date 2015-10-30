// --------------------------------------------------------------------------------------------------------------------
// <copyright file="XmlExtensions.cs" company="">
//   
// </copyright>
// <summary>
//   The xml extensions.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Communication.Every8d
{
    #region

    using System;
    using System.Xml;

    #endregion

    /// <summary>
    /// The xml extensions.
    /// </summary>
    public static class XmlExtensions
    {
        /// <summary>
        /// The get xml inner text.
        /// </summary>
        /// <param name="xmlDoc">
        /// The xml doc.
        /// </param>
        /// <param name="xmlId">
        /// The xml id.
        /// </param>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        public static string GetXmlInnerText(this XmlDocument xmlDoc, string xmlId)
        {
            try
            {
                var idValue = xmlDoc.SelectSingleNode(xmlId).InnerText;
                return idValue.IsEmpty() ? string.Empty : idValue;
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }

        /// <summary>
        /// The get xml inner text int.
        /// </summary>
        /// <param name="xmlDoc">
        /// The xml doc.
        /// </param>
        /// <param name="xmlId">
        /// The xml id.
        /// </param>
        /// <returns>
        /// The <see cref="int"/>.
        /// </returns>
        public static int GetXmlInnerTextInt(this XmlDocument xmlDoc, string xmlId)
        {
            try
            {
                var idValue = xmlDoc.SelectSingleNode(xmlId).InnerText;
                return idValue.IsEmpty() ? 0 : idValue.ToInteger();
            }
            catch (Exception)
            {
                return -1;
            }
        }
    }
}