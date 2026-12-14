using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace EtAndHkIde.CLI.OpenAI
{
    internal class OpenAIService
    {
        private readonly string _apiKey;
        private readonly string url = "https://api.openai.com/v1/";
        private HttpClient _httpClient;

        public OpenAIService(string apiKey)
        {
            _apiKey = apiKey;
            _httpClient = new HttpClient()
            {
                BaseAddress = new Uri(url)
            };
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");
            //_httpClient.DefaultRequestHeaders.Add("Content-Type", "application/json");
        }

        public async Task<string> GenerateTitleAsync(string content)
        {
            var prompt =
                """
                You are generating descriptive titles for historical
                documents in a specialized archive.

                Each document has already been associated with its
                relevant people, businesses, and organizations.

                Generate a very concise (2-5 word) title describing the
                principal subject, event or activity of the document.
                When a document contains multiple unrelated subjects, title only the subject relevant to the archive. 

                Use natural, understated language and title case.

                Focus on the subject relevant to the archive, ignoring
                unrelated information in the document.

                Preserve historical terminology and avoid introducing
                unsupported facts.

                Return only the title.

                Examples
                Text: "E. T. & H. K. Ide have received a car of new wheat and now offer the flour both here and at St. Johnsbury."
                Title: "Car of New Wheat"
                Text: "E. T. & H. K. Ide commenced this morning to raise and repair their store house. Improvements are catching in this vicinity."
                Title: "Storehouse Repairs"
                """;
            var request = new
            {
                model = "gpt-4.1-mini",
                instructions = prompt,
                input = content
            };

            using var response = await _httpClient.PostAsJsonAsync("responses", request);
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadFromJsonAsync<OpenAiResponse>(
                new System.Text.Json.JsonSerializerOptions
                {
                    PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.SnakeCaseLower
                });
            var title = result?.Output?.FirstOrDefault()?.Content?.FirstOrDefault()?.Text;
            Console.WriteLine($"Title: {title}");
            return title;
        }
    }
}
