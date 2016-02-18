using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.Azure.Search;
using Microsoft.Azure.Search.Models;

namespace SearchSamples.Models
{
    // Without this attribute the SDK sends "Title" while the index field is
    // "title": uploads fail, or results come back with every property null.
    [SerializePropertyNamesAsCamelCase]
    public class Article
    {
        [Key, IsFilterable]
        public string Id { get; set; }

        [IsSearchable, Analyzer(AnalyzerName.AsString.EnMicrosoft)]
        public string Title { get; set; }

        [IsSearchable]
        public string Content { get; set; }

        [IsFilterable, IsFacetable]
        public string Category { get; set; }

        [IsFilterable, IsSortable]
        public int? Rating { get; set; }

        [IsFilterable, IsSortable]
        public DateTimeOffset? Published { get; set; }

        // Filled by the enrichment pipeline (key phrase, entity and OCR skills).
        [IsSearchable, IsFilterable, IsFacetable]
        public string[] KeyPhrases { get; set; }

        [IsSearchable, IsFilterable, IsFacetable]
        public string[] Organizations { get; set; }

        [IsSearchable]
        public string[] OcrText { get; set; }
    }
}
