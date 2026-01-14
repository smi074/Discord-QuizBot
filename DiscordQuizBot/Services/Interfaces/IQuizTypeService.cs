using DiscordQuizBot.Models;

namespace DiscordQuizBot.Services
{
    public interface IQuizTypeService
    {
        QuizType GetQuizType(int ID);
    }
}