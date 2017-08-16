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
        }
    }
}
