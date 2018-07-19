using System;
using System.Linq;
using System.Threading;
using Microsoft.Azure.Search;
using NUnit.Framework;
using SearchSamples.Indexing;
using SearchSamples.Querying;

namespace SearchSamples.Tests
{
    /// <summary>
    /// Needs a real search service. Set SEARCH_SERVICE and SEARCH_ADMIN_KEY and run:
    ///   dotnet test --filter "TestCategory=Live"
    /// </summary>
    [TestFixture, Explicit, Category("Live")]
    public class LiveServiceTests
    {
        private ISearchIndexClient _index;

        [OneTimeSetUp]
        public void Connect()
        {
            var service = new SearchServiceClient(
                Environment.GetEnvironmentVariable("SEARCH_SERVICE"),
                new SearchCredentials(Environment.GetEnvironmentVariable("SEARCH_ADMIN_KEY")));
            _index = ArticleIndex.EnsureCreated(service);
        }

        [Test]
        public void Upload_reports_rejected_documents_and_indexes_the_rest()
        {
            var good = TestData.Valid("live-1");
            good.Category = "O'Brien";
            good.Rating = 5;

            var result = Ingestion.Upload(_index, new[] { good, TestData.Valid("bad/key") });

            Assert.That(result.Succeeded, Is.EqualTo(1));
            Assert.That(result.Rejected.Keys, Is.EqualTo(new[] { "bad/key" }));
            Assert.That(result.Failed, Is.Empty);
        }
        }
    }
}
