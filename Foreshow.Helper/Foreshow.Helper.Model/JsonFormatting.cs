// --------------------------------------------------------------------------------------------------------------------
// <copyright file="JsonFormatting.cs" company="">
//   
// </copyright>
// <summary>
//   The json formatting.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Model
{
    // Summary:
    // Specifies formatting options for the Newtonsoft.Json.JsonTextWriter.
    /// <summary>
    ///     The json formatting.
    /// </summary>
    public enum JsonFormatting
    {
        // Summary:
        // No special formatting is applied. This is the default.
        /// <summary>
        ///     The none.
        /// </summary>
        None = 0, 

        // Summary:
        // Causes child objects to be indented according to the Newtonsoft.Json.JsonTextWriter.Indentation
        // and Newtonsoft.Json.JsonTextWriter.IndentChar settings.
        /// <summary>
        ///     The indented.
        /// </summary>
        Indented = 1, 
    }

    public enum JsonNullValueHandling
    {
        Include,
        Ignore,
    }

}