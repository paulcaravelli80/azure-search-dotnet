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

        [Test]
        public void Skillset_has_the_three_skills_in_scope()
        {
            var types = JObject.Parse(EnrichmentDefinitions.Skillset)["skills"].Select(s => (string)s["@odata.type"]);
            Assert.That(types, Is.EqualTo(new[]
            {
                "#Microsoft.Skills.Vision.OcrSkill",
                "#Microsoft.Skills.Text.NamedEntityRecognitionSkill",
                "#Microsoft.Skills.Text.KeyPhraseExtractionSkill"
            }));
        }

        [Test]
        public void Skillset_produces_the_expected_enrichment_paths()
        {
            Assert.That(EnrichmentDefinitions.ProducedPaths(EnrichmentDefinitions.Skillset), Is.EquivalentTo(new[]
            {
                "/document/normalized_images/*/ocrText", "/document/organizations", "/document/keyPhrases"
            }));
        }

        [Test]
        public void Shipped_indexer_mappings_are_consistent_with_skillset_and_index()
        {
            var problems = EnrichmentDefinitions.MappingProblems(
                EnrichmentDefinitions.Skillset, EnrichmentDefinitions.Indexer, IndexFields());
            Assert.That(problems, Is.Empty);
        }

        [Test]
        public void Mapping_from_a_path_no_skill_produces_is_reported()
        {
            var indexer = EnrichmentDefinitions.Indexer.Replace("/document/keyPhrases", "/document/keyphrases");
            var problems = EnrichmentDefinitions.MappingProblems(EnrichmentDefinitions.Skillset, indexer, IndexFields());
            Assert.That(problems, Is.EqualTo(new[] { "no skill produces /document/keyphrases" }));
        }
        }
    }
}
