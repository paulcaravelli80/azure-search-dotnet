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

        public override string ToString() =>
            string.Join("\t", Sample, Outcome, StatusCode.HasValue ? StatusCode.Value.ToString() : "-", Message ?? "");
    }

    /// <summary>
    /// Uploads sample documents one per request and records what the SDK
    /// throws for each. A malformed document makes the service reject the
    /// whole request with 400, so sending them together hides which one is bad.
    /// </summary>
    public static class DefectRepro
    {
        public static IList<ReproResult> Run(ISearchIndexClient index, IEnumerable<KeyValuePair<string, Document>> samples)
        {
            var report = new List<ReproResult>();
            foreach (var sample in samples)
            {
                try
                {
                    index.Documents.Index(IndexBatch.Upload(new[] { sample.Value }));
                    report.Add(new ReproResult { Sample = sample.Key, Outcome = "OK", StatusCode = 200 });
                }
                catch (IndexBatchException e)
                {
                    // Per-document failure inside an accepted request (HTTP 207).
                    var r = e.IndexingResults.First();
                    report.Add(new ReproResult
                    {
                        Sample = sample.Key, Outcome = "IndexBatchException", StatusCode = r.StatusCode, Message = r.ErrorMessage
                    });
                }
                catch (CloudException e)
                {
                    // Whole request rejected: bad key, unknown field, wrong type.
                    report.Add(new ReproResult
                    {
                        Sample = sample.Key,
                        Outcome = "CloudException",
                        StatusCode = e.Response != null ? (int?)e.Response.StatusCode : null,
                        Message = e.Body != null ? e.Body.Message : e.Message
                    });
                }
            }
            return report;
        }
    }
}
