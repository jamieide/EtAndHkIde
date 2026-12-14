namespace EtAndHkIde.CLI.OpenAI
{
    public class OpenAiResponse
    {
        public string? Id { get; set; }
        public string? Status { get; set; }
        public List<OutputItem> Output { get; set; } = [];
        public TokenUsage? Usage { get; set; }
    }

    public class OutputItem
    {
        public string? Type { get; set; }
        public List<ContentItem>? Content { get; set; }
    }

    public class ContentItem
    {
        public string? Type { get; set; }
        public string? Text { get; set; }
    }

    public class TokenUsage
    {
        public int InputTokens { get; set; }
        public int OutputTokens { get; set; }
        public int TotalTokens { get; set; }
    }
}
