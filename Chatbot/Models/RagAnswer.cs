namespace Chatbot.Models
{
    public record RagAnswer(string Answer, List<RagSource> Sources);
}
