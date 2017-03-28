using System.Collections.Generic;
using System.Globalization;
using Microsoft.Azure.Search;
using Microsoft.Azure.Search.Models;
using SearchSamples.Models;

namespace SearchSamples.Querying
{
    public static class Queries
    {
        /// <summary>Fields returned to callers. A test checks each one exists in the index.</summary>
        public static readonly string[] SelectFields = { "id", "title", "category", "rating", "published", "keyPhrases" };

        public const int MaxTop = 1000; // service limit for $top

        // OData string literals escape a single quote by doubling it. Building the
        // filter without this breaks on input such as O'Brien and allows injection.
        public static string Quote(string value) => "'" + value.Replace("'", "''") + "'";
    }
}
