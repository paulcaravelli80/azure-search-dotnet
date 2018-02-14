using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Newtonsoft.Json.Linq;

namespace SearchSamples.Enrichment
{
    /// <summary>
    /// The skillset and indexer are kept as JSON because cognitive skills were
    /// REST-only in the 2017-11-11-Preview API. The checks below catch wiring
    /// mistakes before the indexer runs and fails document by document.
    /// </summary>
    public static class EnrichmentDefinitions
    {
        public const string SkillsetName = "articles-enrichment";
        public const string IndexerName = "articles-indexer";
        }
    }
}
