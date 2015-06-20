#region

using System;
using System.Xml;

#endregion

namespace Foreshow.Helper.Communication.Every8d
{
    public static class XmlExtensions
    {
        public static string GetXmlInnerText(this XmlDocument xmlDoc, string xmlId)
        {
            try
            {
                var idValue = xmlDoc.SelectSingleNode(xmlId).InnerText;
                return idValue.IsEmpty() ? String.Empty : idValue;
            }
            catch (Exception)
            {
                return String.Empty;
            }
        }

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