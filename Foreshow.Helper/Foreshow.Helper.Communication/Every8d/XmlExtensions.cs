using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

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
