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
