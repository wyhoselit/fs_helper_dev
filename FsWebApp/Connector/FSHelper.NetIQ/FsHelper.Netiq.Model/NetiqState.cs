namespace FsHelper.Netiq.Model
{
    #region

    using System.Xml.Serialization;

    #endregion

    public enum NetiqState
    {
        [XmlEnum(Name = "OffLine")]
        OffLine = 10,

        /// The good.
        /// </summary>
        [XmlEnum(Name = "OnLine")]
        OnLine = 50,

        /// <summary>
        ///     The unknown.
        /// </summary>
        [XmlEnum(Name = "Unknown")]
        Unknown = 100
    }
}