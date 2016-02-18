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
    }
}
