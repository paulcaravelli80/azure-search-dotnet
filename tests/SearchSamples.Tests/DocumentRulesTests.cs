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
        }
    }
}
