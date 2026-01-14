using DiscordQuizBot.Enums;

namespace DiscordQuizBot.Services
{
    public interface IQuizFactory
    {
        IQuizConnection GetQuizClass(QuizTypeEnum QT);
    }
}