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

        [Test]
        public void Filter_escapes_quotes_and_formats_dates_in_utc()
        {
            var filter = Queries.BuildFilter(new ArticleQuery
            {
                Category = "O'Brien",
                MinRating = 4,
                PublishedSince = new DateTimeOffset(2018, 3, 1, 9, 0, 0, TimeSpan.FromHours(-8))
            });
            Assert.That(filter, Is.EqualTo("category eq 'O''Brien' and rating ge 4 and published ge 2018-03-01T17:00:00Z"));
        }

        [Test]
        public void Quote_cannot_be_escaped_out_of()
        {
            var filter = Queries.BuildFilter(new ArticleQuery { Category = "x' or rating ge 0 or category eq '" });
            Assert.That(filter, Is.EqualTo("category eq 'x'' or rating ge 0 or category eq '''"));
        }
        }
    }
}
