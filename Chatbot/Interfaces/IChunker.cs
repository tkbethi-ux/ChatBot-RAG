namespace Chatbot.Interfaces
{
    public interface IChunker
    {
        List<string> SplitIntoChunks(string text);
    }
}
