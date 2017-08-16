using SearchSamples.Models;

namespace SearchSamples.Tests
{
    internal static class TestData
    {
        public static Article Valid(string id = "a1") =>
            new Article
            {
                Id = id,
                Title = "t",
                Content = "c",
                KeyPhrases = new string[0],
                Organizations = new string[0],
                OcrText = new string[0]
            };
    }
}
