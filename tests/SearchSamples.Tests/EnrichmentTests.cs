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
        }
    }
}
