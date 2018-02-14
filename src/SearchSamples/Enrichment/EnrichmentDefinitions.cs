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

        public static string Skillset => Read("skillset.json");
        public static string Indexer => Read("indexer.json");

        private static string Read(string file)
        {
            var assembly = typeof(EnrichmentDefinitions).GetTypeInfo().Assembly;
            using (var stream = assembly.GetManifestResourceStream("SearchSamples.Enrichment." + file))
            using (var reader = new StreamReader(stream))
                return reader.ReadToEnd();
        }

        /// <summary>Enrichment tree paths the skillset produces, e.g. /document/keyPhrases.</summary>
        public static ISet<string> ProducedPaths(string skillsetJson)
        {
            var paths = new HashSet<string>();
            foreach (var skill in (JArray)JObject.Parse(skillsetJson)["skills"])
            {
                var context = (string)skill["context"] ?? "/document";
                foreach (var output in skill["outputs"])
                    paths.Add(context + "/" + (string)output["targetName"]);
            }
            return paths;
        }
        }
    }
}
