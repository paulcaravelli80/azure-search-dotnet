using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using SearchSamples.Models;

namespace SearchSamples.Indexing
{
    /// <summary>
    /// Client-side checks for the document defects that make the service
    /// reject a whole batch with HTTP 400.
    /// </summary>
    public static class DocumentRules
    {
        // Keys allow letters, digits, underscore, dash and equals only.
        private static readonly Regex ValidKey = new Regex("^[A-Za-z0-9_=-]+$", RegexOptions.Compiled);
    }
}
