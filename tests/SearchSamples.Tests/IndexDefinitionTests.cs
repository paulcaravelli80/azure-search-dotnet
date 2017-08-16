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

        [Test]
        public void Fields_have_the_attributes_queries_depend_on()
        {
            var fields = ArticleIndex.Definition().Fields.ToDictionary(f => f.Name);
            Assert.That(fields["id"].IsKey, Is.True);
            Assert.That(fields["category"].IsFilterable && fields["category"].IsFacetable, Is.True);
            Assert.That(fields["rating"].IsFilterable, Is.True);
            Assert.That(fields["published"].IsFilterable && fields["published"].IsSortable, Is.True);
            Assert.That(fields["organizations"].IsFilterable && fields["organizations"].IsFacetable, Is.True);
            Assert.That(fields["keyPhrases"].Type, Is.EqualTo(DataType.Collection(DataType.String)));
        }

        [Test]
        public void Every_selected_field_exists_in_the_index()
        {
            var names = ArticleIndex.Definition().Fields.Select(f => f.Name).ToList();
            Assert.That(Queries.SelectFields, Is.SubsetOf(names));
        }

        [Test]
        public void Missing_indexed_field_is_detected_before_upload()
        {
            var live = ArticleIndex.Definition();
            live.Fields = live.Fields.Where(f => f.Name != "keyPhrases" && f.Name != "ocrText").ToList();
            Assert.That(ArticleIndex.MissingFields(live, ArticleIndex.Definition()),
                Is.EqualTo(new[] { "keyPhrases", "ocrText" }));
        }

        [Test]
        public void Identical_schemas_report_nothing_missing()
        {
            Assert.That(ArticleIndex.MissingFields(ArticleIndex.Definition(), ArticleIndex.Definition()), Is.Empty);
        }
    }
}
