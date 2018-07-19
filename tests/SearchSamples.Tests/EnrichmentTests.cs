using System;
using System.Linq;
using System.Net.Http;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using SearchSamples.Enrichment;
using SearchSamples.Indexing;

namespace SearchSamples.Tests
{
    [TestFixture]
    public class EnrichmentTests
    {
        private static string[] IndexFields() =>
            ArticleIndex.Definition().Fields.Select(f => f.Name).ToArray();
        }
    }
}
