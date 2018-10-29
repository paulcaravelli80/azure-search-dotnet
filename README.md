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
