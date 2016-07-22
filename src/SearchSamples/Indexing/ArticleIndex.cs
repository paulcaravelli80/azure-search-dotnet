using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Azure.Search;
using Microsoft.Azure.Search.Models;
using SearchSamples.Models;

namespace SearchSamples.Indexing
{
    public static class ArticleIndex
    {
        public const string Name = "articles";

        public static Index Definition() =>
            new Index { Name = Name, Fields = FieldBuilder.BuildForType<Article>() };
    }
}
