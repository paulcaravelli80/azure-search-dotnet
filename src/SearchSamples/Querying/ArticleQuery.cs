using System;

namespace SearchSamples.Querying
{
    public class ArticleQuery
    {
        public string Text { get; set; }
        public string Category { get; set; }
        public string Organization { get; set; }
        public int? MinRating { get; set; }
        public DateTimeOffset? PublishedSince { get; set; }
        public int Top { get; set; } = 20;
        public int Skip { get; set; }
    }
}
