using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Azure.Search;
using Microsoft.Azure.Search.Models;
using Microsoft.Rest.Azure;

namespace SearchSamples.Diagnostics
{
    public class ReproResult
    {
        public string Sample { get; set; }
        public string Outcome { get; set; }   // OK, IndexBatchException, CloudException
        public int? StatusCode { get; set; }
        public string Message { get; set; }
        }
    }
}
