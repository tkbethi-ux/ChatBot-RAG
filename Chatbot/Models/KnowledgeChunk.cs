namespace Chatbot.Models
{
    public class KnowledgeChunk
    {
        public required string SourceFile { get; set; }
        public required int ChunkIndex { get; set; }
        public required string Text { get; set; }
        public required float[] Embedding { get; set; }
    }
}
