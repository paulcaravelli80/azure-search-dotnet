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

        public static IList<string> Validate(Article doc)
        {
            var problems = new List<string>();
            if (string.IsNullOrEmpty(doc.Id)) problems.Add("id is required");
            else if (!ValidKey.IsMatch(doc.Id)) problems.Add("id has characters a key cannot contain");
            else if (doc.Id.StartsWith("_")) problems.Add("id cannot start with an underscore");

            // The service rejects null for Collection(Edm.String); send an empty array.
            if (doc.KeyPhrases == null) problems.Add("keyPhrases must be an empty array, not null");
            if (doc.Organizations == null) problems.Add("organizations must be an empty array, not null");
            if (doc.OcrText == null) problems.Add("ocrText must be an empty array, not null");
            return problems;
        }

        /// <summary>Makes any string a legal key (URL-safe base64 without padding).</summary>
        public static string SafeKey(string raw) =>
            Convert.ToBase64String(Encoding.UTF8.GetBytes(raw)).Replace('+', '-').Replace('/', '_').TrimEnd('=');
    }
}
