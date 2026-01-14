namespace DiscordQuizBot.Services
{
    public interface ITextService
    {
        int GetLevenshteinDistance(string s, string t);
    }
}