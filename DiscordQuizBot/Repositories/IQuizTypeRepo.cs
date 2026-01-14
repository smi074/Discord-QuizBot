using DiscordQuizBot.Helpers;
using DiscordQuizBot.Models;

namespace DiscordQuizBot.Repositories
{
    public interface IQuizTypeRepo
    {
        ISQLHelper Sql { get; }

        List<QuizType> GetAllQuizTypes();
    }
}