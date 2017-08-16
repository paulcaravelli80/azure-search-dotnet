using System;
using NUnit.Framework;
using SearchSamples.Querying;

namespace SearchSamples.Tests
{
    [TestFixture]
    public class QueryFilterTests
    {
        [Test]
        public void Filter_is_null_when_no_criteria_are_set()
        {
            Assert.That(Queries.BuildFilter(new ArticleQuery { Text = "search" }), Is.Null);
        }
        }
    }
}
