// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ArrayOfProfileDefinition.cs" company="">
//   
// </copyright>
// <summary>
//   The array of profile definition.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Status.Model
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Xml.Serialization;

    #endregion

    /// <summary>
    /// The array of profile definition.
    /// </summary>
    [Serializable]
    [XmlRoot("ArrayOfProfileDefinition")]
    public class ArrayOfProfileDefinition
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ArrayOfProfileDefinition"/> class.
        /// </summary>
        public ArrayOfProfileDefinition()
        {
            // ProfileDefinition = new List<ProfileDefinition>();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ArrayOfProfileDefinition"/> class.
        /// </summary>
        /// <param name="profileDefinition">
        /// The profile definition.
        /// </param>
        public ArrayOfProfileDefinition(params ProfileDefinition[] profileDefinition)
        {
            ProfileDefinition = profileDefinition.ToList();
        }

        // [XmlArrayItem("ProfileDefinition", typeof(ProfileDefinition))]
        // http://stackoverflow.com/questions/364253/how-to-deserialize-xml-document
        // http://stackoverflow.com/questions/134224/generating-an-xml-serialization-assembly-as-part-of-my-build/8798289#8798289
        /// <summary>
        /// Gets or sets the profile definition.
        /// </summary>
        [XmlElement("ProfileDefinition")]
        public List<ProfileDefinition> ProfileDefinition { get; set; }
    }
}