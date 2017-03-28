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

        public static string BuildFilter(ArticleQuery q)
        {
            var clauses = new List<string>();
            if (!string.IsNullOrEmpty(q.Category))
                clauses.Add("category eq " + Quote(q.Category));
            if (!string.IsNullOrEmpty(q.Organization))
                clauses.Add("organizations/any(o: o eq " + Quote(q.Organization) + ")");
            if (q.MinRating.HasValue)
                clauses.Add("rating ge " + q.MinRating.Value.ToString(CultureInfo.InvariantCulture));
            if (q.PublishedSince.HasValue)
                clauses.Add("published ge " + q.PublishedSince.Value.UtcDateTime
                    .ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture));
            return clauses.Count == 0 ? null : string.Join(" and ", clauses);
        }
    }
}
