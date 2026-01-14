using DiscordQuizBot.Models;

namespace DiscordQuizBot.Services
{
    public interface IQuestionService
    {
        string GetFact(Question q, int Type);
        bool ValidAnswer(Question q, string answer);
    }
}