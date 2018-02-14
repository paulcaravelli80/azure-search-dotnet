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

        /// <summary>
        /// Problems in the indexer's output field mappings: a source no skill
        /// produces, or a target field the index does not have.
        /// </summary>
        public static IList<string> MappingProblems(string skillsetJson, string indexerJson, IEnumerable<string> indexFields)
        {
            var produced = ProducedPaths(skillsetJson);
            var fields = new HashSet<string>(indexFields);
            var problems = new List<string>();
            foreach (var mapping in JObject.Parse(indexerJson)["outputFieldMappings"])
            {
                var source = (string)mapping["sourceFieldName"];
                var target = (string)mapping["targetFieldName"];
                if (!produced.Contains(source)) problems.Add("no skill produces " + source);
                if (!fields.Contains(target)) problems.Add("index has no field " + target);
            }
            var targets = JObject.Parse(indexerJson)["outputFieldMappings"].Select(m => (string)m["targetFieldName"]).ToList();
            foreach (var dup in targets.GroupBy(t => t).Where(g => g.Count() > 1))
                problems.Add("field " + dup.Key + " is mapped more than once");
            return problems;
        }
    }
}
