using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace SearchSamples.Enrichment
{
    /// <summary>Creates or updates the skillset and indexer over REST.</summary>
    public class EnrichmentClient
    {
        public const string ApiVersion = "2017-11-11-Preview";

        private readonly HttpClient _http;
        private readonly string _serviceName;
        private readonly string _adminKey;

        public EnrichmentClient(HttpClient http, string serviceName, string adminKey)
        {
            _http = http;
            _serviceName = serviceName;
            _adminKey = adminKey;
        }

        public Task PutSkillsetAsync() =>
            PutAsync("skillsets", EnrichmentDefinitions.SkillsetName, EnrichmentDefinitions.Skillset);

        public Task PutIndexerAsync() =>
            PutAsync("indexers", EnrichmentDefinitions.IndexerName, EnrichmentDefinitions.Indexer);

        public Uri ResourceUri(string collection, string name) =>
            new Uri("https://" + _serviceName + ".search.windows.net/" + collection + "/" + name + "?api-version=" + ApiVersion);

        private async Task PutAsync(string collection, string name, string json)
        {
            var request = new HttpRequestMessage(HttpMethod.Put, ResourceUri(collection, name))
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
            request.Headers.Add("api-key", _adminKey);
            var response = await _http.SendAsync(request).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                throw new InvalidOperationException("PUT " + collection + "/" + name + " -> " + (int)response.StatusCode + ": " + body);
            }
        }
    }
}
