namespace Chatbot.Models
{
    public class OpenAIOptions
    {
        public string ApiKey { get; set; } = "";
        public string EmbeddingModel { get; set; } = "text-embedding-3-small";
        public string ChatModel { get; set; } = "gpt-4.1-mini";
        public int TopK { get; set; } = 6;
        public int ChunkSizeCharacters { get; set; } = 1800;
        public int ChunkOverlapCharacters { get; set; } = 200;
    }
}
