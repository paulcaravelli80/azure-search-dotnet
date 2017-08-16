using System.Linq;
using Microsoft.Azure.Search.Models;
using NUnit.Framework;
using SearchSamples.Indexing;
using SearchSamples.Querying;

namespace SearchSamples.Tests
{
    [TestFixture]
    public class IndexDefinitionTests
    {
        [Test]
        public void Field_names_are_camel_case_like_the_serialized_documents()
        {
            var names = ArticleIndex.Definition().Fields.Select(f => f.Name).ToList();
            Assert.That(names, Is.EquivalentTo(new[]
            {
                "id", "title", "content", "category", "rating", "published", "keyPhrases", "organizations", "ocrText"
            }));
        }
        }
    }
}
