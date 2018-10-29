# 05 - Azure Search integration (.NET)

NOT COMPILED: no .NET SDK was available where this was written. The C# files
were syntax-parsed only. Run `dotnet test tests/SearchSamples.Tests` and fix
whatever the compiler reports before relying on it.

## Purpose

A C# library that sets up a search index, uploads documents, runs filtered
queries and wires cognitive skills into indexing, with NUnit regression tests
for the defects that usually break such an integration. A small console tool
reproduces indexing defects from sample documents (the intern work).

It is written against the SDK of that period, Microsoft.Azure.Search 5.x
(2018), and the 2017-11-11-Preview REST API where cognitive skills first
appeared. That SDK is retired; current code uses Azure.Search.Documents.

## Resume bullets covered

| Bullet | Where |
|---|---|
| C# components for configuring indexes, ingesting documents and filtered queries through the .NET SDK | `Indexing/ArticleIndex.cs`, `Indexing/Ingestion.cs`, `Querying/Queries.cs` |
| Regression coverage for API compatibility and error handling: missing indexed fields, malformed documents, unexpected query responses | `tests/SearchSamples.Tests/` |
| Cognitive Services integrations for OCR, entity recognition and key phrase extraction in indexing | `Enrichment/` |
| Intern: search utilities, reproducing indexing and query defects with sample documents, documenting SDK error cases | `Diagnostics/DefectRepro.cs`, `tools/DefectRepro/`, `samples/defects/` |

## Layout

```
src/SearchSamples/
  Models/Article.cs                    document model with index attributes
  Indexing/ArticleIndex.cs             index definition, schema drift check
  Indexing/DocumentRules.cs            client-side document validation, safe keys
  Indexing/Ingestion.cs                batched upload, partial failures, retries
  Querying/ArticleQuery.cs, Queries.cs OData filter builder and search parameters
  Enrichment/skillset.json             OCR, entity and key phrase skills
  Enrichment/indexer.json              indexer with output field mappings
  Enrichment/EnrichmentDefinitions.cs  consistency checks for the two files
  Enrichment/EnrichmentClient.cs       creates the skillset and indexer over REST
  Diagnostics/DefectRepro.cs           one-document-per-request repro
tools/DefectRepro/                     console runner for the repro
samples/defects/                       sample documents, one defect each
tests/SearchSamples.Tests/             NUnit tests; LiveServiceTests needs a real service
```

## Design notes

- A malformed document makes the service reject the whole request. Documents
  are validated on the client first, so one bad document does not block a
  batch of a thousand.
- A partial failure (HTTP 207) is retried only for the documents that failed,
  and only when a retry can help.
- Filter values are quoted by doubling single quotes. One test checks that a
  value cannot break out of its quotes.
- A test checks that every field a query selects exists in the index, and
  that every indexer output mapping has a skill producing it and an index
  field receiving it. Those mismatches otherwise show up only at run time.

## Sample documents and the expected result

Expected from the service's documented rules; not run here.

| File | Defect | Expected |
|---|---|---|
| `01-valid.json` | none | OK |
| `02-key-with-slash.json` | key contains `/` | request rejected (400) |
| `03-unknown-field.json` | field not in the index | request rejected (400) |
| `04-wrong-type.json` | text in a numeric field | request rejected (400) |
| `05-null-collection.json` | null for a collection field | request rejected (400) |
| `06-missing-key.json` | no key | request rejected (400) |

## Run

```
dotnet test tests/SearchSamples.Tests
dotnet test tests/SearchSamples.Tests --filter "TestCategory=Live"
dotnet run --project tools/DefectRepro -- samples/defects
```

The last two need `SEARCH_SERVICE` and `SEARCH_ADMIN_KEY`.

## Limits

- Not compiled (see the top of this file). Package versions in the project
  files are from memory and may need adjusting.
- `Ingestion.Upload` retry logic is covered only by the live tests.
- The library targets netstandard2.0 and the tests net8.0, so the tests can
  run on a current runtime.
