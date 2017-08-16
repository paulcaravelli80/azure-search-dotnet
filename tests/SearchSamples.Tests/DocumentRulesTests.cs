using NUnit.Framework;
using SearchSamples.Indexing;

namespace SearchSamples.Tests
{
    [TestFixture]
    public class DocumentRulesTests
    {
        [Test]
        public void Well_formed_document_has_no_problems()
        {
            Assert.That(DocumentRules.Validate(TestData.Valid()), Is.Empty);
        }

        [TestCase(null, "id is required")]
        [TestCase("", "id is required")]
        [TestCase("docs/2018/report.pdf", "id has characters a key cannot contain")]
        [TestCase("report 2018", "id has characters a key cannot contain")]
        [TestCase("_hidden", "id cannot start with an underscore")]
        public void Malformed_key_is_rejected(string id, string expected)
        {
            Assert.That(DocumentRules.Validate(TestData.Valid(id)), Does.Contain(expected));
        }

        [TestCase("abc-123")]
        [TestCase("ABC_123")]
        [TestCase("a=b")]
        public void Legal_keys_pass(string id)
        {
            Assert.That(DocumentRules.Validate(TestData.Valid(id)), Is.Empty);
        }

        [Test]
        public void Null_collection_is_rejected()
        {
            var doc = TestData.Valid();
            doc.KeyPhrases = null;
            Assert.That(DocumentRules.Validate(doc), Is.EqualTo(new[] { "keyPhrases must be an empty array, not null" }));
        }

        [Test]
        public void All_problems_are_reported_together()
        {
            var doc = TestData.Valid("bad/key");
            doc.Organizations = null;
            doc.OcrText = null;
            Assert.That(DocumentRules.Validate(doc), Has.Count.EqualTo(3));
        }

        [Test]
        public void SafeKey_turns_a_path_into_a_valid_key()
        {
            var key = DocumentRules.SafeKey("docs/2018/report+final?.pdf");
            Assert.That(DocumentRules.Validate(TestData.Valid(key)), Is.Empty);
        }

        [Test]
        public void SafeKey_is_stable_and_distinct()
        {
            Assert.That(DocumentRules.SafeKey("a/b"), Is.EqualTo(DocumentRules.SafeKey("a/b")));
            Assert.That(DocumentRules.SafeKey("a/b"), Is.Not.EqualTo(DocumentRules.SafeKey("a/c")));
        }
    }
}
