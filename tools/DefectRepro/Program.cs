// Usage:
//   set SEARCH_SERVICE and SEARCH_ADMIN_KEY, then
//   dotnet run --project tools/DefectRepro -- samples/defects
//
// Uploads every *.json file in the folder as one document and prints a
// tab-separated report: sample, outcome, HTTP status, message.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Azure.Search;
using Microsoft.Azure.Search.Models;
using Newtonsoft.Json;
using SearchSamples.Diagnostics;
using SearchSamples.Indexing;

namespace DefectReproTool
{
    public static class Program
    {
        public static int Main(string[] args)
        {
            var service = Environment.GetEnvironmentVariable("SEARCH_SERVICE");
            var key = Environment.GetEnvironmentVariable("SEARCH_ADMIN_KEY");
            if (args.Length != 1 || string.IsNullOrEmpty(service) || string.IsNullOrEmpty(key))
            {
                Console.Error.WriteLine("usage: DefectRepro <folder>   (needs SEARCH_SERVICE and SEARCH_ADMIN_KEY)");
                return 2;
            }

            var samples = Directory.GetFiles(args[0], "*.json").OrderBy(p => p, StringComparer.Ordinal)
                .Select(p => new KeyValuePair<string, Document>(
                    Path.GetFileName(p), JsonConvert.DeserializeObject<Document>(File.ReadAllText(p))))
                .ToList();

            var client = new SearchServiceClient(service, new SearchCredentials(key));
            var index = ArticleIndex.EnsureCreated(client);
            var report = DefectRepro.Run(index, samples);

            Console.WriteLine("sample\toutcome\tstatus\tmessage");
            foreach (var line in report) Console.WriteLine(line);
            return report.All(r => r.Outcome == "OK") ? 0 : 1;
        }
    }
}
