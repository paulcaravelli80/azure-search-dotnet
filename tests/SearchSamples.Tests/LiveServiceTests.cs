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
        }
    }
}
