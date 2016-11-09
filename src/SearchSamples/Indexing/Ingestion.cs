using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Microsoft.Azure.Search;
using Microsoft.Azure.Search.Models;
using SearchSamples.Models;

namespace SearchSamples.Indexing
{
    public class IngestResult
    {
        public int Succeeded { get; set; }

        /// <summary>Stopped by client-side validation; never sent.</summary>
        public IDictionary<string, string> Rejected { get; } = new Dictionary<string, string>();

        /// <summary>Sent and refused by the service, after retries where they apply.</summary>
        public IDictionary<string, string> Failed { get; } = new Dictionary<string, string>();
    }

    public static class Ingestion
    {
        public const int BatchSize = 1000; // service limit per request

        public static IngestResult Upload(ISearchIndexClient index, IEnumerable<Article> docs, int maxAttempts = 3,
            Action<TimeSpan> wait = null)
        {
            if (wait == null) wait = Thread.Sleep;
            var result = new IngestResult();
            var valid = new List<Article>();
            foreach (var doc in docs)
            {
                var problems = DocumentRules.Validate(doc);
                if (problems.Count == 0) valid.Add(doc);
                else result.Rejected[doc.Id ?? "(no id)"] = string.Join("; ", problems);
            }

            for (var i = 0; i < valid.Count; i += BatchSize)
            {
                var docsInBatch = valid.Skip(i).Take(BatchSize).ToList();
                var batch = IndexBatch.MergeOrUpload(docsInBatch);
                var pending = docsInBatch.Count;
                for (var attempt = 1; ; attempt++)
                {
                    try
                    {
                        index.Documents.Index(batch);
                        result.Succeeded += pending;
                        break;
                    }
                    catch (IndexBatchException e)
                    {
                        // 207: some documents were indexed, some were not.
                        var failed = e.IndexingResults.Where(r => !r.Succeeded).ToList();
                        result.Succeeded += pending - failed.Count;

                        // Only throttled or conflicting writes are worth resending;
                        // a document refused for its content fails the same way again.
                        var retry = e.FindFailedActionsToRetry(batch, d => d.Id);
                        var retryKeys = new HashSet<string>(retry.Actions.Select(a => a.Document.Id));
                        var lastAttempt = attempt >= maxAttempts;
                        foreach (var r in failed.Where(r => lastAttempt || !retryKeys.Contains(r.Key)))
                            result.Failed[r.Key] = r.ErrorMessage;
                        if (lastAttempt || retryKeys.Count == 0) break;

                        batch = retry;
                        pending = retryKeys.Count;
                        wait(TimeSpan.FromSeconds(Math.Pow(2, attempt)));
                    }
                }
            }
            return result;
        }
    }
}
