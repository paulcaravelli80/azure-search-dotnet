using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Azure.Search;
using Microsoft.Azure.Search.Models;
using SearchSamples.Models;

namespace SearchSamples.Indexing
{
    public static class ArticleIndex
    {
        public const string Name = "articles";

        public static Index Definition() =>
            new Index { Name = Name, Fields = FieldBuilder.BuildForType<Article>() };

        public static ISearchIndexClient EnsureCreated(SearchServiceClient service)
        {
            if (service.Indexes.Exists(Name))
            {
                var missing = MissingFields(service.Indexes.Get(Name), Definition());
                if (missing.Count > 0)
                    throw new InvalidOperationException(
                        "Index '" + Name + "' is missing fields: " + string.Join(", ", missing) +
                        ". Add them before uploading; documents that carry them are rejected.");
            }
            else
            {
                service.Indexes.Create(Definition());
            }
            return service.Indexes.GetClient(Name);
        }

        // Defect class: "missing indexed fields". The model gained a property
        // but the live index was never updated.
        public static IList<string> MissingFields(Index live, Index expected) =>
            expected.Fields.Select(f => f.Name)
                .Except(live.Fields.Select(f => f.Name), StringComparer.Ordinal)
                .ToList();
    }
}
